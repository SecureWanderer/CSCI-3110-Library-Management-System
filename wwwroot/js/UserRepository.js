export class UserRepository {
    #baseAddress;

    constructor(baseAddress) {
        this.#baseAddress = baseAddress; // e.g. "/User"
    }

    async #send(path = "", options = {}) {
        const response = await fetch(`${this.#baseAddress}${path}`, options);
        if (!response.ok) {
            const detail = await response.text();
            throw new Error(`HTTP ${response.status} ${response.statusText}: ${detail}`);
        }
        if (response.status === 204) return null;
        return response.json();
    }

    search(searchTerm) {
        return this.#send(`/Search?searchTerm=${encodeURIComponent(searchTerm)}`);
    }
}