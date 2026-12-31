# URL Shortener HLD Review — Week 1 vs. Ch. 8

Comparison between my Week 1 HLD (`URL_Shortener_HLD.pdf`) and *System Design Interview* Ch. 8 (*Design A URL Shortener*).

---

## 3 Things I Got Right

1. **High-Level Architecture (`User → Load Balancer → Servers → Cache / DB`)**
   - My core topology matches the book's architecture almost 1-to-1: placing multiple stateless servers behind a load balancer removes the single-server SPOF, and putting a cache in front of the database handles the read-heavy redirect workload.

2. **Caching Strategy & Eviction Policies**
   - I applied the cache-aside pattern on reads (check cache → read DB on miss → populate cache) and went beyond the book by specifying eviction policies—**LFU + TTL** on the server cache fits a URL shortener well since viral/hot links take most of the traffic while cold or expired links get evicted.

3. **Back-of-the-Envelope Capacity Estimation**
   - My calculations for write/read QPS (`38` writes/sec, `3,800` reads/sec), 5-year storage (`3 TB`), and bandwidth (`0.019 MB/s` in, `1.9 MB/s` out) were mathematically accurate for the given assumptions.

---

## 3 Things the Book Did Differently

1. **HTTP `301` vs. `302` Redirects Instead of a Custom Client-Side Local Cache**
   - My design assumed "Local Cache" on the client, The book distinguishes **301** (permanent redirect cached natively by the browser to reduce server load) from **302** (temporary redirect where every click hits the server to support analytics).
   - **Would I change my design?** **Yes** — Returning HTTP `301` handles browser-side caching natively without needing a custom client cache, and explicitly choosing between `301` and `302` defines the server-load vs. analytics trade-off.

2. **Deriving Short-URL Length from Total Records (`62^n`)**
   - I didn't compute the total number of URLs over time or define the allowed character set (`[0-9, a-z, A-Z]`, 62 characters), so I missed determining the required short-code length. The book used its 10-year record count (`365B`) to find `62^7 ≈ 3.5 trillion` (`n = 7`), directly connecting capacity estimation to the design.
   - **Would I change my design?** **Yes** — Calculating total records and short-code length upfront ensures the keyspace actually fits the system's scale instead of leaving capacity numbers disconnected from the design.

3. **Resolving Hash Collisions & Avoiding Excessive DB Lookups**
   - Although I chose truncated hashing knowing collisions would occur, I didn't specify how to resolve conflicts (the book suggests recursively appending a predefined string and re-hashing) or how to avoid querying the database on every write (using a **Bloom filter**).
   - **Would I change my design?** **Yes** — Choosing hashing without a concrete collision-resolution flow and Bloom filter (or switching to a collision-free approach) leads to expensive DB checks and degraded write performance as data grows.

---

## Week 1 Short-Code Decision Re-Check (Hash vs. Counter vs. Pre-Generated Keys)

**Did my choice survive?** **No.**

**Justification:**

- **Incomplete trade-off analysis:** I didn't thoroughly evaluate the pros and cons of each option—in particular, I dismissed counters assuming multi-server/multi-DB setups couldn't coordinate them, overlooking **Distributed Unique ID Generators** which solve uniqueness at scale.
- **Unfinished hash design:** I left hash collisions unsolved (no predefined-string append + re-hash loop), didn't tie hash length to keyspace math (`62^n`), and didn't mention using **Bloom filters** to avoid frequent DB existence checks on writes.
- **Switching to the book's approach:** Pairing **Base 62 conversion** with a **Distributed Unique ID Generator** eliminates collisions and read-before-write DB checks altogether, making the write path simpler and faster (accepting the trade-offs of operating an ID generator and sequential-ID predictability).
