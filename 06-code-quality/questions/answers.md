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

To ensure code quality standard adherence, it is necessary to set up appropriate tools (formatter, linter, secret scanner) and put their config under source control for visibility and traceablity of changes.

Secondly, additional checks can be incorporated into CI pipeline; these checks should serve as quality gates and block low quality code from being merged into main branches. 

Lastly, it is proven that vast and long style guides don't work. It is better to automate everything that is possible and keep only the rest of conventions and guidelines in written form.

For the legacy projects, introduction of new style guide rule sets may be quite disturbing. It is better to add style fixes incrementally and separately from feature development and bugfixes. And the focus should be on code changed and updated often. More stable code changes may be posponed.

### 4. Which are the pros and cons of the SonarQube analyzer? Think of a criterion to use it on a project?

SonarQube pros:

- Multi-language support (dozens of techologies)
- Universality (all major analysis types under one hood)
- Security scanner included in the free tier

Cons:

- Free version is provisioned only in self-hosted mode (additional maintenance burden)
- Many useful features are included only in paid tiers
- Specialized tools (linters, formatters) are often better in their results than generalized SonarQube

A big, multilingual project with a requirement to keep code quality in one place, in uniform manner - it is a good fit for SonarQube utilization. Leaner systems with fewer technologies in use and scarce budgets may be worse matches for the tool.

### 5. What are the quality gates?

Quality gates are checkpoints in the delivery process which may stop the process from merging, deploying or releaseing until agreed standards and conventions are met.

This technique (usually automated) lets software developers ensure the quality of their work early, while the code is still not in production.

A good practice to make the quality gates fast while keeping a backdoor plan to override them in case of urgent changes to introduce.