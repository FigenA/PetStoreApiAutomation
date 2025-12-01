
# 🐾 PetStore API Automation Framework  
### End-to-end API automation for the PetStore Sample API using C#, SpecFlow, NUnit, RestSharp & Allure

## 📘 Overview

This automation framework validates the **PetStore Sample API**:  
👉 https://petstoresampleapi.apimatic.dev/

It is built on modern C# testing practices with a fully modular structure, reusable API clients, environment-based configuration, and beautiful **Allure test reports**.

## 📁 Project Structure

```
PetStoreApiAutomation
│
├── API
│   ├── Clients
│   │   └── PetClient.cs          # Wrapper for all Pet endpoints
│   └── Models                    # Strongly-typed request/response classes
│
├── Core
│   ├── Base
│   │   └── ApiBaseClient.cs      # HTTP request builder using RestSharp
│   ├── Configuration             # ConfigManager & environment handling
│   └── Reporting                 # Allure setup 
│
├── Features                       # SpecFlow feature files (.feature)
├── StepDefinitions                # Step definitions for feature steps
│
├── TestData
│   ├── image-pet.jpeg            # Example payload assets
│   └── ...                       # Extra data files
│
├── allureConfig.json             # Allure configuration
├── appsettings.json              # Default configuration
├── Hooks.cs                      # SpecFlow hooks (Before/After steps)
└── specflow.json                 # SpecFlow configuration
```

## 🛠️ Tech Stack

| Layer | Technology |
|-------|------------|
| Test Framework | **SpecFlow (Gherkin)** |
| Test Runner | **NUnit** |
| API Client | **RestSharp** |
| Reporting | **Allure Reports** |
| Config | **Microsoft.Extensions.Configuration** |
| Language | **C# (.NET 8)** |

## 🚀 Key Capabilities

✔ Create Pet  
✔ Get Pet by ID  
✔ Update Pet  
✔ Delete Pet  
✔ Query pets by status  
✔ Negative testing  
✔ SpecFlow table-driven testing  
✔ ScenarioContext data sharing  
✔ Allure reporting with step details  
✔ Multi-environment support  

## 🧪 Example Feature

## 💻 Running Tests

### Restore dependencies
```
dotnet restore
```

### Run tests
```
dotnet test
```

### Run with environment
```
dotnet test -- 'TestRunParameters.Parameter(name="Environment", value="server2")'
```

## 📊 Allure Reporting

Generate results:
```
allure serve allure-results
```

## 🧱 Architecture Diagram

```
SpecFlow (Gherkin)
      │
Step Definitions
      │
API Clients --> RestSharp --> PetStore API
      │
Assertions (NUnit)
      │
Allure Reporting
```

