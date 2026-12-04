# Bulela Mbanyana – Portfolio

My personal portfolio site, built with **ASP.NET Core Razor Pages (.NET 10)**. It shows my experience, projects, skills and education, lets visitors download my CV, and has a contact form that saves messages to a private inbox.

## Run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
dotnet run
```

Then open the address shown in the terminal (for example `https://localhost:5001`).

In Visual Studio: open `BulelaPortfolio.csproj` and press **F5**.

## Change the content

Everything on the page comes from **`Data/profile.json`**: intro, contact details, pipeline panel, experience, projects, skills and education. Edit that file and refresh the page. The site picks up changes without a restart.

To update the CV download, replace **`wwwroot/files/Bulela-Mbanyana-CV.pdf`** with a new PDF of the same name.

## Contact form and inbox

Messages from the contact form are saved to `App_Data/messages.json` on your computer, or to the persistent `home/data/portfolio` folder on Azure App Service. `App_Data` is ignored by Git, so messages never end up on GitHub.

To read them, go to **`/Inbox`** and enter the inbox password. Set the password first:

- **On your computer:** `dotnet user-secrets init` then `dotnet user-secrets set "Inbox:Password" "choose-a-strong-password"`
- **On Azure App Service:** Configuration → Application settings → add `Inbox__Password` (two underscores)

Until a password is set, the inbox stays switched off.

## Project structure

```
Data/profile.json          All page content
Models/Profile.cs          Classes matching profile.json, plus ContactMessage
Services/ProfileService.cs Loads profile.json and reloads it when it changes
Services/MessageStore.cs   Saves and reads contact messages (JSON file, thread-safe)
Pages/Index                Home page and contact form (validation, honeypot spam check, Post-Redirect-Get)
Pages/Inbox                Password-protected list of messages
Pages/Shared/_Layout       Header, navigation and footer
wwwroot/css/site.css       All styles, responsive down to mobile
wwwroot/js/site.js         Mobile menu
.github/workflows          GitHub Actions: restore, build and publish on every push
```

## Deploy to Azure App Service

1. In Visual Studio, right-click the project → **Publish** → **Azure** → **Azure App Service (Windows or Linux)**.
2. Create a new App Service on the **Free (F1)** plan, then click **Publish**.
3. In the Azure portal, add the `Inbox__Password` application setting.

Or from the command line:

```bash
dotnet publish -c Release -o publish
```

and zip-deploy the `publish` folder.

## Built with

C#, ASP.NET Core Razor Pages, .NET 10, System.Text.Json, HTML and CSS, GitHub Actions.
