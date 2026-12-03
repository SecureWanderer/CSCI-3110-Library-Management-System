export class BookRepository {
  #baseAddress;

  constructor(baseAddress) {
    this.#baseAddress = baseAddress; // e.g. "/api/books"
  }

  async #send(path = "", options = {}) {
    const response = await fetch(`${this.#baseAddress}${path}`, options);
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

  read(id) {
    return this.#send(`/${encodeURIComponent(id)}`);
  }
}
