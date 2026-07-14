# qa-ex-gui-testing-1.

![NUnit](https://img.shields.io/badge/NUnit-3.13-blue) ![Selenium](https://img.shields.io/badge/Selenium-4.8-green) ![.NET](https://img.shields.io/badge/.NET-8.0-purple) ![Docker](https://img.shields.io/badge/Docker-Compose-blue)

## Description
Automated GUI tests for the nopCommerce online store using Selenium WebDriver and NUnit in C#.
The tests verify the landing page title and logo of the store.

## 🛠️ Tech Stack
- **Language:** C#
- **Testing Framework:** NUnit
- **Browser Automation:** Selenium WebDriver
- **Browser Driver:** ChromeDriver
- **System Under Test:** nopCommerce (via Docker)

## 📁 Project Structure
qa-ex-gui-testing-1/
├── test/
│   ├── ViewFrontPage.cs      # Main test file
│   └── test.csproj           # Project configuration
├── nopCommerce/
│   └── docker-compose.yml    # Runs nopCommerce locally
└── .lms/
└── exercises.toml        # School submission file

## ✅ Prerequisites
- .NET 8.0
- Chrome browser
- Docker
- WSL/Ubuntu (for running Docker)

## ⚙️ Installation
Clone the repo:
```bash
git clone git@github.com:Thapelosegwe11/qa-ex-gui-testing-1.git
cd qa-ex-gui-testing-1
```

## 🐳 Running nopCommerce with Docker
Open Ubuntu terminal and run:
```bash
sudo dockerd &
cd ~/nopCommerce
docker-compose up
```

If nopcommerce_web exits after installation, restart it:
```bash
docker container start nopcommerce_web
```

Verify nopCommerce is running at:
http://localhost:90

## 🧪 Running the Tests
Open Git Bash inside the project folder and run:
```bash
cd test
dotnet test
```

## 📋 Test Cases
| Test | Description | Expected Result |
|------|-------------|-----------------|
| TestFrontPage | Opens nopCommerce home page | Page title contains "nopCommerce" |
| TestFrontPage | Verifies logo alt text | Alt text equals "Your store name" |

## 🔧 Troubleshooting
- **Site can't be reached** — Make sure Docker is running and nopcommerce_web container is started
- **.NET version error** — Make sure you have .NET 8.0 installed
- **ChromeDriver error** — Make sure Chrome browser is up to date

## 📄 License
This project is for educational purposes at WeThinkCode_.
