
window.ieradumuStorage = (() => {
    const databaseName = "IeradumuParvaldnieksDb";
    const databaseVersion = 1;

    const ieradumuStoreName = "ieradumi";
    const pendingStoreName = "pendingChanges";

    // Atver IndexedDB datubazi.
    function atvertDatubazi() {
        return new Promise((resolve, reject) => {
            const request = indexedDB.open(
                databaseName,
                databaseVersion
            );

            request.onupgradeneeded = event => {
                const db = event.target.result;

                if (!db.objectStoreNames.contains(ieradumuStoreName)) {
                    db.createObjectStore(
                        ieradumuStoreName,
                        { keyPath: "id" }
                    );
                }

                if (!db.objectStoreNames.contains(pendingStoreName)) {
                    db.createObjectStore(
                        pendingStoreName,
                        { keyPath: "id" }
                    );
                }
            };

            request.onsuccess = () => resolve(request.result);

            request.onerror = () =>
                reject(request.error);
        });
    }

    // Normalizē lietotāja ID.
    function normalizetLietotajaId(lietotajaId) {
        const id = String(lietotajaId ?? "")
            .trim()
            .toLowerCase();

        if (!id) {
            throw new Error(
                "Lietotāja ID nav norādīts."
            );
        }

        return id;
    }

    // Iegūst ieraksta īpašnieka ID.
    function iegutLietotajaId(ieraksts) {
        const id =
            ieraksts?.lietotajsID ??
            ieraksts?.LietotajsID ??
            ieraksts?.lietotajsId ??
            ieraksts?.LietotajsId;

        return String(id ?? "")
            .trim()
            .toLowerCase();
    }

    // Pārbauda, vai ieraksts pieder lietotājam.
    function parbauditPiederibu(
        ieraksts,
        lietotajaId
    ) {
        if (iegutLietotajaId(ieraksts) !== lietotajaId) {
            throw new Error(
                "Ieraksts nepieder pašreizējam lietotājam."
            );
        }
    }

    // Iegūst tikai konkrētā lietotāja ieradumus.
    async function iegutVisusIeradumus(lietotajaId) {
        const id = normalizetLietotajaId(lietotajaId);
        const db = await atvertDatubazi();

        return new Promise((resolve, reject) => {
            const transaction =
                db.transaction(
                    ieradumuStoreName,
                    "readonly"
                );

            const store =
                transaction.objectStore(
                    ieradumuStoreName
                );

            const request = store.getAll();

            request.onsuccess = () => {
                const ieradumi = request.result.filter(
                    ieradums =>
                        iegutLietotajaId(ieradums) === id
                );

                resolve(ieradumi);
            };

            request.onerror = () =>
                reject(request.error);
        });
    }

    // Iegūst konkrēta lietotāja ieradumu pēc ID.
    async function iegutIeradumu(id, lietotajaId) {
        const lietotajaIdNormalizets =
            normalizetLietotajaId(lietotajaId);

        const db = await atvertDatubazi();

        return new Promise((resolve, reject) => {
            const transaction =
                db.transaction(
                    ieradumuStoreName,
                    "readonly"
                );

            const store =
                transaction.objectStore(
                    ieradumuStoreName
                );

            const request = store.get(id);

            request.onsuccess = () => {
                const ieradums = request.result;

                if (
                    ieradums &&
                    iegutLietotajaId(ieradums) ===
                    lietotajaIdNormalizets
                ) {
                    resolve(ieradums);
                }
                else {
                    resolve(null);
                }
            };

            request.onerror = () =>
                reject(request.error);
        });
    }

    // Saglabā konkrēta lietotāja ieradumu.
    async function saglabatIeradumu(
        ieradums,
        lietotajaId
    ) {
        const id = normalizetLietotajaId(lietotajaId);

        parbauditPiederibu(ieradums, id);

        const db = await atvertDatubazi();

        return new Promise((resolve, reject) => {
            const transaction =
                db.transaction(
                    ieradumuStoreName,
                    "readwrite"
                );

            const store =
                transaction.objectStore(
                    ieradumuStoreName
                );

            store.put(ieradums);

            transaction.oncomplete = () =>
                resolve();

            transaction.onerror = () =>
                reject(transaction.error);
        });
    }

    // Saglabā ieradumu un tā gaidošo izmaiņu vienā transakcijā.
    async function saglabatIeradumuUnIzmainu(
        ieradums,
        izmaina,
        lietotajaId
    ) {
        const id = normalizetLietotajaId(lietotajaId);

        parbauditPiederibu(ieradums, id);
        parbauditPiederibu(izmaina, id);

        const db = await atvertDatubazi();

        return new Promise((resolve, reject) => {
            const transaction =
                db.transaction(
                    [
                        ieradumuStoreName,
                        pendingStoreName
                    ],
                    "readwrite"
                );

            const ieradumuStore =
                transaction.objectStore(
                    ieradumuStoreName
                );

            const pendingStore =
                transaction.objectStore(
                    pendingStoreName
                );

            ieradumuStore.put(ieradums);
            pendingStore.put(izmaina);

            transaction.oncomplete = () =>
                resolve();

            transaction.onerror = () =>
                reject(transaction.error);
        });
    }

    // Aizvieto tikai konkrētā lietotāja ieradumus.
    async function aizvietotIeradumus(
        ieradumi,
        lietotajaId
    ) {
        const id = normalizetLietotajaId(lietotajaId);

        // Pārbauda visus saņemtos ieradumus.
        for (const ieradums of ieradumi) {
            parbauditPiederibu(ieradums, id);
        }

        const db = await atvertDatubazi();

        return new Promise((resolve, reject) => {
            const transaction =
                db.transaction(
                    ieradumuStoreName,
                    "readwrite"
                );

            const store =
                transaction.objectStore(
                    ieradumuStoreName
                );

            const request = store.getAll();

            request.onsuccess = () => {
                // Dzēš tikai pašreizējā lietotāja ieradumus.
                for (const esošais of request.result) {
                    if (
                        iegutLietotajaId(esošais) === id
                    ) {
                        store.delete(esošais.id);
                    }
                }

                // Saglabā jaunākos datus.
                for (const ieradums of ieradumi) {
                    store.put(ieradums);
                }
            };

            request.onerror = () =>
                reject(request.error);

            transaction.oncomplete = () =>
                resolve();

            transaction.onerror = () =>
                reject(transaction.error);
        });
    }

    // Iegūst tikai konkrētā lietotāja gaidošās izmaiņas.
    async function iegutGaidosasIzmainas(lietotajaId) {
        const id = normalizetLietotajaId(lietotajaId);
        const db = await atvertDatubazi();

        return new Promise((resolve, reject) => {
            const transaction =
                db.transaction(
                    pendingStoreName,
                    "readonly"
                );

            const store =
                transaction.objectStore(
                    pendingStoreName
                );

            const request = store.getAll();

            request.onsuccess = () => {
                const izmainas = request.result.filter(
                    izmaina =>
                        iegutLietotajaId(izmaina) === id
                );

                resolve(izmainas);
            };

            request.onerror = () =>
                reject(request.error);
        });
    }

    // Pievieno konkrētā lietotāja gaidošo izmaiņu.
    async function pievienotGaidosuIzmainu(
        izmaina,
        lietotajaId
    ) {
        const id = normalizetLietotajaId(lietotajaId);

        parbauditPiederibu(izmaina, id);

        const db = await atvertDatubazi();

        return new Promise((resolve, reject) => {
            const transaction =
                db.transaction(
                    pendingStoreName,
                    "readwrite"
                );

            const store =
                transaction.objectStore(
                    pendingStoreName
                );

            store.put(izmaina);

            transaction.oncomplete = () =>
                resolve();

            transaction.onerror = () =>
                reject(transaction.error);
        });
    }

    // Dzēš gaidošo izmaiņu tikai tās īpašniekam.
    async function nonemtGaidosuIzmainu(
        id,
        lietotajaId
    ) {
        const lietotajaIdNormalizets =
            normalizetLietotajaId(lietotajaId);

        const db = await atvertDatubazi();

        return new Promise((resolve, reject) => {
            const transaction =
                db.transaction(
                    pendingStoreName,
                    "readwrite"
                );

            const store =
                transaction.objectStore(
                    pendingStoreName
                );

            const request = store.get(id);

            request.onsuccess = () => {
                const izmaina = request.result;

                if (
                    izmaina &&
                    iegutLietotajaId(izmaina) ===
                    lietotajaIdNormalizets
                ) {
                    store.delete(id);
                }
            };

            request.onerror = () =>
                reject(request.error);

            transaction.oncomplete = () =>
                resolve();

            transaction.onerror = () =>
                reject(transaction.error);
        });
    }

    return {
        iegutVisusIeradumus,
        iegutIeradumu,
        saglabatIeradumu,
        saglabatIeradumuUnIzmainu,
        aizvietotIeradumus,
        iegutGaidosasIzmainas,
        pievienotGaidosuIzmainu,
        nonemtGaidosuIzmainu
    };
})();