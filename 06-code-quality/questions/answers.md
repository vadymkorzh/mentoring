### 1. Which NFRs are affected by the code quality? What are the code quality metrics?

Code quality affects the following non-functional requirements:

- Readability and maintainability: high-quality code is much easier to understand, change, and maintain.
- Performance: best practices make high-quality code performant.
- Security: security-first approach lets the solution avoid vulnerabilities.

There are several key code quality metrics applied in the industry:

- Cyclomatic and cognitive complexity (reflects how easy it is to test and understand the system)
- Coupling and cohesion (low coupling and high cohesion is a goal)
- Code coverage (80%+ of code covered by unit tests is a desired baseline)
- Vulnerability count/severity (accounts for first- and third-party code)
- Code churn (if high, it's a sign that the requirements are not clear)

### 2. What are the goals of static code analysis? How many code analyzers can be used on a project?

Static analysis processes source code in order to find code smells, anti-patterns, logical errors, security vulnerabilities before runtime. In addition, code style checks and compliance analysis may be performed at this stage.

The number of static analyzers is limited only by common sense and budget. Keeping its count around 3-6 tools for a monolingual repository is a norm, this figure grows if there are different technologies used in the solution. As a bare minimum, there should be a formatting/code style analyzer, security scanner, linter, secret scanner.

In any case, static analysis findings should be treated as inputs for human review due to proliferate false positives produced by the tools.

### 3. How to ensure every team member will follow a style guide? How to apply style guide for the legacy projects?



### 4. Which are the pros and cons of the SonarQube analyzer? Think of a criterion to use it on a project?



### 5. What are the quality gates?