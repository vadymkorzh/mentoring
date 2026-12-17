### 1. What is orchestration?

Orchestration is a set of techniques to manage a set of working systems in a consistent and predictable way. Orchestration systems are very popular in handling containerized solutions.

Following responsibilities (applied to container orchestration) are typical for orchestration solutions:
- Provisioning (creation and deployment of containers)
- Scaling and load-balancing (since containers are easy to scale out)
- Health checks (orchestrator may restart a container or start a new instance)

### 2. What is containerization and the pros and cons of using it?

Containerization is a technology that revolves arount a notion of a container - a package which encapsulates an application along with all its dependencies (libraries, configuration files, runtimes). 

Pros: 
- Containers effectively address the 'it works on my machine' - they run consistently in different environments.
- Containers are lightweight, consuming much less computer resources compared to VMs.
- Startup of a containers is generally quick (no need to boot an OS).

Cons: 
- Containers are not ideally isolated from the hosting runtime which poses security risks.
- Managing fleets of containers (a widespread practice nowadays) is challenging.
- Container images from public sources can carry security vulnerabilities.

### 3. What is the difference between containerization and virtualization?

In essence, containers don't carry guest OS inside them, which makes them more lightweight in many ways than virtual machines (virtualization key artifacts). Containers function sharing host OS kernel and only contain the app with its necessary dependencies.

Despite all the advantages, some security issues inherent to containerization don't exist with virtualized applications.

### 4. Explain the usage flow of Docker & Kubernetes.

Docker and Kubernetes are very often used together to host and orchestrate containerized applications.

Docker is responsible for building and managin images and hosting continers using its runtime.

Kubernetes is an orchestrator, it manages multiple containers (from a few to thousands), and is responsible for provisioning, scaling, load-balancing, networking, health of the containers.

Kubernetes defines the containers in its manifest (YAML files). Then the containers are physically created as logical pods on physical nodes. Once the containers are running, K8s handles scaling, self-healing, rolling updates.

### 5. What are the best practices for containerization?

From security perspective, it is depreciated running the app in a container with elevated priviliges (root user) as it might pose a risk in case if the container is compromised. Additionally, images must be scanned for security vulnerabilities and kept regularly updated.

It is better to keep images lean, including the bare minimum needed for the app (runtime, not the full-fledged OS). A single process is strongly recommended to be run in a container, which makes many concerns simpler.

When orchestrating, it is necessary to set up limits of resource usage for containers to prevent starvation.

### 6. How is Docker CI different from classic CI pipeline?

In many ways Docker CI supercedes the classic CI pipeline.

First, in the classic CI pipeline environments are usually preconfigured (like physical servers or VMs), and keeping them consistent with the production is a maintenance hell.

Second, Docker CI makes integration tesing much easier. All the integration services (DBs, message buses, caches, etc.) migth be spawn fast on each test run, and tore down afterwards.

Third, usually Docker CI produces a container as its artifact, and a container holds everything necessary for running it inside, no preconfigured environment is needed. The classic CI usually creates an archive of binaries.