### 1. What does an API gateway do? What is the implementation of the API gateways?

API Gateway is an architectural pattern and/or its implementation that provides a single entry point that sits in front of a set of subsystems (microservices, applications). Clients use this and only this point to interact with the distributed system, avoiding the burden of the knowledge of its internal structure.

Common API Gateway responsibilities: 

- Routing/dispatching
- Authentication and authorization
- Security (e.g., TLS termination, IP whitelisting)
- Rate limiting and throttling
- Transformation (for requests and responses)
- Load banancing
- Response caching

There is plenty of API gateway implementations in the wild, they can be grouped into two classes - self-hosted and cloud-based:

- Self-hosted: Kong, Traefik, Envoy
- Cloud-based: Azure API Management, Amazon API Gateway

### 2. Compare cloud-based gateways with the self-hosted ones, when choose either of them?

Cloud-based gateways can boast lower operational overhead compared to self-hosted solutions. It can be beneficial for small teams without a budget for DevOps and maintenance.

However, this comes at the cost of control and customization possibilities: self-hosted gateways are much more flexible in this concern and can be fine-tuned for any kind of specific requirements.

If compliance and data residence concerns are high (specific industries like finance or healthcare), then self-hosted gateways fit better into this requirement.

When your solution already resides majorly in one cloud (AWS, GCP, Azure), cloud-managed solutions provide native and seemless integration with the existing resources. Cross-cloud setups would require a self-hosted gateway not bound to any cloud vendor. 

### 3. What is Backend for Frontend (BFF) pattern? What are the pros and cons of it?

Backend for Frontend is a pattern related to API Gateway, and it presumes existence of a setup of several API gateways dedicated to specific clients (form factors like web clients, mobile, API clients, etc.) 

A single API gateway that serves multiple different types of clients can become rigid and monolithic. BFF pattern lets mitigate this by decoupling code fine-tuned for specific needs of different clients. This can facilitate service growth in the long run.

At the same time, having several separate services instead of one introduce additionan operational load and complexity. Code duplication is another issue that any BFF implementation might face.

### 4. How can you degrade or improve API Gateway performance?

There are several best practices and anti-patterns existing for API gateway performance.

Best practices:

- Implement caching: it is common to cache responses and/or auth tokens
- Place gateway geographically close to the protected resources
- Protect backend services with rate limiting/throttling/circuit breakers
- Implement lightweight gateways able to scale out in response to spikes in usage

Anti-patterns:

- No auth token caching: polling remote identity servers on every request can deteriorate performance
- CPU- and memory-heavy transformations and computations on every request: deep payload transformation, encryption/decryption, etc.
- Sequential synchronous requests in order to aggregate data for a response.