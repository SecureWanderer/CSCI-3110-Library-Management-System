export class GenreRepository {
  #baseAddress;
  #token;

  constructor(baseAddress, token) {
    this.#baseAddress = baseAddress;
    this.#token = token;
  }

  // Every request carries the anti-forgery token in a header
  async #send(path = "", options = {}) {
    const response = await fetch(`${this.#baseAddress}${path}`, {
      ...options,
      headers: { RequestVerificationToken: this.#token, ...options.headers },
    });
    if (!response.ok) {
      const detail = await response.text();
      throw new Error(
        `HTTP ${response.status} ${response.statusText}: ${detail}`,
      );
    }

    if (response.status === 204) return null;
    return response.json();
  }

  readAll() {
    return this.#send();
  }

  create(genre) {
    return this.#send("", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(genre),
    });
  }

  delete(id) {
    return this.#send(`/${encodeURIComponent(id)}`, { method: "DELETE" });
  }
}