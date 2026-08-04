# QA Engineering Roadmap Guide

## What this roadmap is

The QA Engineering Roadmap is a structured learning guide for people who want to understand software testing and progress into test automation. It explains what to learn, why each subject matters, and the recommended order.

The roadmap is suitable for:

- Beginners entering software testing
- Manual testers moving into automation
- QA engineers learning C#
- Developers moving into quality engineering
- Testers preparing a practical portfolio or interviews

This public website is documentation. It does not track learner progress or require an account. LearningPortal is the separate guided-learning application for lessons, exercises, assessments, and detailed project instructions.

## Recommended learning order

Follow the core stages in order when you are new to QA. Experienced learners may review the outcomes of an earlier stage and skip it when they can demonstrate those skills in practice.

| Stage | Course | Why it comes here | Estimated study time |
|---:|---|---|---|
| 1 | QA Foundations | Establishes testing principles, test design, defect reporting, and Agile vocabulary | 4 weeks |
| 2 | Technical Foundations | Introduces C#, .NET, HTTP, HTML, SQL, command-line work, and Git | 6 weeks |
| 3 | Web Application Testing | Applies testing concepts to browsers and Playwright automation | 6 weeks |
| 4 | API Testing | Tests service behavior, contracts, authentication, errors, and data without relying on a UI | 5 weeks |
| 5 | Mobile Application Testing | Covers Android risks and Appium automation using a local emulator | 6 weeks |
| 6 | Automation Framework Engineering | Organizes individual tests into maintainable automation architecture | 7 weeks |
| 7 | QA Workflow and CI/CD | Integrates testing into pull requests, pipelines, reports, triage, and release decisions | 5 weeks |
| 8 | Professional QA Skills | Develops communication, review, interview, and portfolio-presentation skills | 4 weeks |
| Optional | Bonus Courses | Adds performance, accessibility, security basics, and optional containers | Self-paced |

The full core roadmap is approximately 43 weeks at a steady part-time pace. This is a planning estimate, not a deadline.

## Courses and outcomes

### 1. QA Foundations

Learn this first because automation does not replace testing judgment.

Topics:

- Software development and testing lifecycles
- Testing principles and test levels
- Functional and non-functional testing
- Smoke, regression, exploratory, and acceptance testing
- Test scenarios, test cases, and test data
- Defect lifecycle, severity, and priority
- Agile and Scrum fundamentals

You are ready to proceed when you can:

- Convert a requirement into useful test scenarios
- Write a test case with clear steps and expected results
- Report a reproducible defect with appropriate evidence
- Explain the difference between severity and priority
- Choose a suitable test technique for a stated risk

Suggested evidence: a test plan, test cases, exploratory notes, and sample defect reports for a small application.

### 2. Technical Foundations

This stage provides the technical vocabulary used throughout automation.

Topics:

- C# types, methods, collections, records, classes, and exceptions
- Asynchronous C# and basic object-oriented design
- HTML, CSS selectors, browser behavior, and HTTP
- JSON and request/response inspection
- SQL with local SQLite data
- Git branches, commits, merges, and pull requests
- Command-line and project navigation

You are ready to proceed when you can:

- Create and run a .NET project from the command line
- Write a small NUnit test in C#
- Read an HTTP request and response
- Identify useful HTML elements and attributes
- Query a SQLite table
- Commit work on a Git branch

Suggested evidence: a small C# test project with documented setup and Git history.

### 3. Web Application Testing

The primary automation tool is Playwright for .NET. Selenium is an optional comparison.

Topics:

- Browser contexts, pages, navigation, and user interactions
- Role, label, text, and test-id locators
- Playwright auto-waiting and web-first assertions
- NUnit fixtures, setup, teardown, and test data
- Page objects and reusable workflows
- Cross-browser and parallel execution
- Screenshots, traces, video, and HTML reports

You are ready to proceed when you can:

- Automate an important user journey without fixed sleeps
- Select elements using stable, user-facing locators
- Explain a failed test using a trace or screenshot
- Run the same tests in Chromium, Firefox, and WebKit
- Keep test intent separate from low-level browser operations

Suggested project: Web Login Automation or E-commerce Web Regression Suite.

### 4. API Testing

Use Bruno for exploration and C# `HttpClient` with NUnit for automated checks.

Topics:

- REST, resources, methods, headers, status codes, and JSON
- OpenAPI and Swagger documentation
- Bruno collections and environments
- Positive, negative, boundary, and contract testing
- Authentication, authorization, token expiry, and roles
- Serialization and response validation with `HttpClient`
- Local mocks and test-data management

You are ready to proceed when you can:

- Read an OpenAPI contract and identify test conditions
- Build and explain requests in Bruno
- Automate an API workflow with `HttpClient`
- Validate more than a status code
- Test invalid input, authentication failures, and state changes

Suggested project: Authentication API Test Suite or REST API Automation Framework.

### 5. Mobile Application Testing

Required exercises use Android Emulator, Appium, and UiAutomator2. No paid device cloud or iOS hardware is required.

Topics:

- Mobile testing risks and Android application structure
- Android Studio, Android SDK, and emulator setup
- Appium server, Appium Inspector, and UiAutomator2
- Accessibility IDs and stable mobile locators
- Gestures, orientation, permissions, and application lifecycle
- Offline behavior, reconnection, and synchronization
- Screenshots, logs, and failure diagnosis

You are ready to proceed when you can:

- Start a repeatable local Android test environment
- Inspect and automate a native application flow
- Use stable locators instead of screen coordinates
- Test permissions, rotation, and network changes
- Collect evidence for a mobile automation failure

Suggested project: Android Mobile Automation or Offline Mobile Synchronization Tests.

### 6. Automation Framework Engineering

This course should follow hands-on web, API, or mobile automation experience. Framework design is easier to understand after encountering real duplication and failure modes.

Topics:

- Test, domain, service, driver, configuration, and data layers
- Dependency injection and interfaces
- Environment configuration without secrets in source control
- Test-data builders and reusable clients
- Logging, screenshots, traces, reports, and other evidence
- Isolation, parallel safety, retry policy, and flaky-test control
- Balancing reuse with readable test intent

You are ready to proceed when you can:

- Explain the responsibilities of each framework layer
- Add a new test without changing unrelated layers
- Run tests against more than one configured environment
- Diagnose failures from collected evidence
- Identify when abstraction improves or harms readability

Suggested project: Unified Web and API Framework.

### 7. QA Workflow and CI/CD

Automation becomes valuable when it provides timely, trusted delivery information.

Topics:

- Requirement review and risk-based test planning
- Test strategy and appropriate automation scope
- Pull-request checks and regression selection
- GitHub Actions workflows and matrix execution
- Reports, artifacts, caching, and failure evidence
- Defect triage and investigation
- Quality gates and release recommendations

You are ready to proceed when you can:

- Propose a test approach based on product risk
- Run appropriate checks in a GitHub Actions pipeline
- Preserve useful reports and failure artifacts
- Triage product failures separately from test failures
- Communicate remaining release risk clearly

Suggested project: Complete GitHub Actions QA Pipeline.

### 8. Professional QA Skills

Technical findings matter only when a team can understand and act on them.

Topics:

- Clear status, risk, and defect communication
- Bug advocacy and constructive disagreement
- Test-code and testability reviews
- Portfolio organization and repository walkthroughs
- Manual, API, web, mobile, and coding interview practice
- Explaining technical decisions with evidence

You are ready to complete the roadmap when you can:

- Present a testing decision in terms of risk and evidence
- Review test code constructively
- Explain a difficult defect investigation
- Demonstrate at least two complete portfolio projects
- Describe what you would improve next and why

Suggested project: End-to-End QA Capstone.

## Optional bonus courses

Complete these when they match the needs of your role or project:

- Performance testing with Apache JMeter
- Accessibility testing using automated checks and manual review
- Security-testing fundamentals in safe local environments
- Containers with Podman or Docker Engine

Bonus subjects supplement the core roadmap. They do not replace testing foundations, automation practice, or professional workflow skills.

## Weekly learning process

A useful weekly rhythm is:

1. Learn one focused concept.
2. Reproduce the example yourself.
3. Change the example and observe the result.
4. Apply it to a small exercise without copying instructions line by line.
5. Record what failed and how you diagnosed it.
6. Commit the work with a clear README.
7. Explain the result to another person.

A reasonable part-time schedule is 6–8 hours per week:

- 2 hours for concepts and examples
- 3–4 hours for hands-on practice
- 1 hour for review and notes
- 1 hour for portfolio documentation or presentation practice

## Portfolio expectations

A strong QA portfolio should show decisions and evidence, not only source code. Each project should include:

- A clear project objective
- Setup and execution instructions
- Test scope and excluded scope
- Representative positive and negative tests
- Test-data approach
- Failure diagnostics or reports
- Known limitations
- A short explanation of important design decisions
- A working local build; CI can be added when the project reaches that stage

Recommended portfolio sequence:

1. Web Login Automation
2. REST API Automation Framework
3. Android Mobile Automation
4. Unified Web and API Framework
5. Complete GitHub Actions QA Pipeline
6. End-to-End QA Capstone

## Free tooling

The required roadmap uses free or open-source tools:

- .NET, C#, and the .NET CLI
- NUnit
- Playwright for .NET
- Bruno open-source edition
- `HttpClient`, curl, OpenAPI, and Swagger UI
- Appium, UiAutomator2, Android Studio, and Android Emulator
- Git and GitHub Free
- GitHub Actions within included free usage
- SQLite
- Apache JMeter
- Visual Studio Code or another free editor

Paid IDE editions, hosted databases, commercial device clouds, paid browser grids, and premium reporting services are not required.

## How to present the roadmap to a QA audience

### Short introduction

> This roadmap describes the progression from understanding software quality to delivering reliable automation in a professional workflow. It starts with test design because tools cannot decide what matters. It then adds the technical foundations needed to automate web, API, and mobile systems. The final stages focus on maintainable framework design, CI/CD, communication, and portfolio evidence.

### Main points to explain

1. **The order is intentional.** Testing judgment comes before automation architecture.
2. **Automation is broader than UI testing.** The roadmap covers web, API, mobile, data, and delivery workflows.
3. **Every stage produces evidence.** Learners create test assets, executable checks, reports, and projects.
4. **Tools are not the final objective.** The objective is reliable information about product quality and risk.
5. **The roadmap is adaptable.** Experienced QA engineers can begin at the first stage whose outcomes they cannot yet demonstrate.
6. **The required path is free.** Learners can complete it locally without paid services.

### Suggested 10-minute presentation

| Time | Topic | Message |
|---:|---|---|
| 1 minute | Purpose | The roadmap removes uncertainty about what a modern QA engineer should learn next. |
| 2 minutes | Foundations | Test design and technical foundations prevent fragile, tool-driven automation. |
| 3 minutes | Testing tracks | Web, API, and mobile tracks address different product risks and use different automation layers. |
| 2 minutes | Engineering and delivery | Framework design and CI/CD make tests maintainable and useful to the wider team. |
| 1 minute | Projects | Portfolio projects prove that the learner can apply the skills. |
| 1 minute | Next action | Assess current skills and begin at the first stage whose outcomes cannot yet be demonstrated. |

### Questions to ask the QA audience

- Which roadmap outcomes can you already demonstrate with a project or work example?
- Which testing layer currently creates the most risk for your team?
- Are your automated failures easy to diagnose?
- Which checks should run during pull requests, nightly builds, or releases?
- What portfolio evidence would best demonstrate your next target role?

## Getting started

1. Open the public roadmap page.
2. Review the outcomes for QA Foundations.
3. If you can demonstrate every outcome, review Technical Foundations next.
4. Begin at the first stage containing unfamiliar or unproven outcomes.
5. Select one related project as the completion evidence for that stage.
6. Use LearningPortal when guided lessons or exercises are available.

Do not measure progress only by completed reading. Progress means being able to perform the outcome, explain the decision, and show evidence.
