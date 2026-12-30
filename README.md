# Jobbkompassen – Ludwig

Local personal job-search workspace for Ludwig Andersson. It stores candidate and application data in a local SQLite database, imports job ads from text, permitted public pages, PDF, DOCX and TXT, evaluates fit, drafts a tailored letter, and exports an editable DOCX CV.

## Start

Requirements: .NET 10 SDK. Open PowerShell in this folder:

```powershell
dotnet restore
dotnet run --urls http://127.0.0.1:5000
```

Open `http://127.0.0.1:5000`. The app reads `OPENAI_API_KEY` from the workspace `.env.local` by walking up from the project directory. The key stays server-side and is never returned to the browser. `OPENAI_MODEL` is optional and defaults to `gpt-6.3-astra`.

The OpenAI API is billed separately from ChatGPT. AI-backed extraction, matching and cover-letter generation require API access and available API billing. Basic text, DOCX and TXT import, local storage, profile editing and DOCX CV export work without AI. PDF text extraction and AI features require the configured API.

## Automatic Platsbanken search

Use **Hitta nya jobb** to search current Platsbanken ads for up to five semicolon-separated search phrases. The app adds Stockholm, imports new ads, skips duplicates and immediately calculates a profile match for each ad. Arbetsförmedlingen currently lists JobSearch as public and requiring no API key or registration. Matching uses the configured OpenAI API and may incur API charges.

Automatic discovery currently uses Platsbanken. LinkedIn's terms prohibit automated scraping without written authorization, so LinkedIn and other account-protected boards are not crawled. Those ads can still be imported manually by URL or pasted text when available.

## Traineekoll

Open **Traineekoll** and choose **Uppdatera program** to fetch public program listings from [TraineeGuiden](https://www.traineeguiden.se/trainee-program/) and current trainee/graduate ads from Platsbanken. The app shows the application opening window, last application date, program start date when the source provides it, and a profile match. Source wording is kept for approximate dates; verify dates on the original listing before applying. Matching uses the configured OpenAI API and may incur API charges.

Job rows also show the publication date returned by the source. If an already saved Platsbanken ad has no publication date, running **Hitta nya jobb** again fills it when the source returns one.

## Data and privacy

SQLite data and generated documents are stored under `data/`, which is ignored by Git. The app binds to loopback by default. Importing a URL is user initiated, blocks local/private IP targets, refuses redirects, and does not sign in or bypass site restrictions. If a site blocks fetching or requires an account, paste its job description instead.

Job descriptions and profile facts sent to OpenAI are sent only for the feature you request. Requests set `store: false`. Treat generated assessments and letters as drafts: verify every claim and requirement. No application is submitted automatically.

## Playwright application helper

Start the app, then in another terminal:

```powershell
cd scripts
npm install
npx playwright install chromium
npm run assist -- <job-id>
```

The helper opens the saved job URL in a visible browser and fills only empty, visible, editable fields whose labels confidently match saved profile fields. It skips passwords, file inputs, hidden fields, unknown questions, CAPTCHA and MFA. It never clicks Submit. Review every field and submit manually. Use only on sites where you are permitted to automate form entry.

## Current boundaries

- Automatic searches are started by you from the app; there is no background polling or unattended crawling.
- LinkedIn, Indeed and vendor portals may require sign-in or disallow automated fetching. The app supports pasted job text when fetching is not available.
- PDF and DOCX source-CV extraction is not implemented yet; DOCX/PDF job ads are supported as described above. The initial candidate profile is editable and seeded from the supplied CV facts.
- PDF CV output uses the browser's print-to-PDF flow; the app exports an editable DOCX directly.
- The Playwright helper uses the job's saved URL. If that is only an ad page, open the application form yourself and use the Jobbkompassen application assistant for verified copyable answers.
