import { chromium } from "playwright";
import readline from "node:readline/promises";
import { stdin, stdout } from "node:process";

const jobId = process.argv[2];
const baseUrl = process.env.JOBHUB_URL || "http://127.0.0.1:5000";
if (!jobId) {
  console.error("Usage: npm run assist -- <job-id>");
  process.exit(2);
}

const dataResponse = await fetch(`${baseUrl}/api/jobs/${encodeURIComponent(jobId)}/assistant-data`);
if (!dataResponse.ok) throw new Error(`JobHub API returned ${dataResponse.status}. Is the app running?`);
const { profile, job } = await dataResponse.json();
const targetUrl = job.applicationUrl || job.url;
if (!targetUrl) throw new Error("This job has no URL. Add/open the application URL in JobHub first.");
const parsedTarget = new URL(targetUrl);
if (!["http:", "https:"].includes(parsedTarget.protocol) || ["localhost", "127.0.0.1", "::1"].includes(parsedTarget.hostname) || parsedTarget.hostname.endsWith(".local")) {
  throw new Error("The browser helper only opens public HTTP(S) job or application pages.");
}

const fields = [
  { labels: [/full.?name/i, /^name$/i, /namn/i], value: profile.name, label: "name" },
  { labels: [/e.?mail/i, /epost/i], value: profile.email, label: "email" },
  { labels: [/phone/i, /mobile/i, /telefon/i], value: profile.phone, label: "phone" },
  { labels: [/city/i, /location/i, /ort/i, /plats/i], value: profile.location, label: "location" },
  { labels: [/education/i, /utbildning/i], value: profile.education, label: "education" },
  { labels: [/employment history/i, /work experience/i, /erfarenhet/i, /arbetsliv/i], value: profile.experience, label: "experience" },
  { labels: [/skills/i, /technical skills/i, /kompetens/i, /teknik/i], value: profile.skills, label: "skills" }
];

const browser = await chromium.launch({ headless: false });
const page = await browser.newPage();
await page.goto(targetUrl, { waitUntil: "domcontentloaded", timeout: 45000 });
console.log(`Opened ${job.company} — ${job.title}`);
console.log("Review the page and its terms before using any field. CAPTCHA, MFA and hidden/blocked controls are left alone.");

const filled = [];
for (const item of fields) {
  if (!item.value) continue;
  const candidates = page.getByLabel(item.labels[0], { exact: false });
  // Labels vary between Swedish and English forms, so inspect only visible, editable, non-secret controls.
  const controls = page.locator("input:not([type=hidden]):not([type=password]):not([type=file]), textarea");
  const count = await controls.count();
  let done = false;
  for (let i = 0; i < count && !done; i++) {
    const control = controls.nth(i);
    if (!(await control.isVisible().catch(() => false)) || !(await control.isEditable().catch(() => false))) continue;
    const type = (await control.getAttribute("type") || "text").toLowerCase();
    if (["password", "file", "checkbox", "radio", "submit", "button"].includes(type)) continue;
    const attrs = [await control.getAttribute("name"), await control.getAttribute("id"), await control.getAttribute("placeholder"), await control.getAttribute("aria-label")].filter(Boolean).join(" ");
    const associated = await control.evaluate(el => {
      const label = el.labels?.[0]?.innerText || "";
      return `${label} ${el.closest("label")?.innerText || ""}`;
    }).catch(() => "");
    const signature = `${attrs} ${associated}`;
    if (!item.labels.some(re => re.test(signature))) continue;
    const current = await control.inputValue().catch(() => "");
    if (current.trim()) continue;
    await control.fill(item.value).catch(() => {});
    if ((await control.inputValue().catch(() => "")) === item.value) { filled.push(item.label); done = true; }
  }
  void candidates;
}

console.log(`Filled: ${filled.length ? filled.join(", ") : "no confidently identified empty fields"}.`);
console.log("No submit button was clicked. Complete unknown questions yourself, review every value, and submit manually.");
console.log("Press Enter here when you have finished reviewing to close the helper browser.");
const rl = readline.createInterface({ input: stdin, output: stdout });
await rl.question("");
rl.close();
await browser.close();
