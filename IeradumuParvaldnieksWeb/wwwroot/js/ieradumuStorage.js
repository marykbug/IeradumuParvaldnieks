window.ieradumuStorage = (() => {
    const databaseName = "IeradumuParvaldnieksDb";
    const databaseVersion = 1;

    const ieradumuStoreName = "ieradumi";
    const pendingStoreName = "pendingChanges";

    function atvertDatubazi() {
        return new Promise((resolve, reject) => {
            const request = indexedDB.open(databaseName, databaseVersion);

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

    async function iegutVisusIeradumus() {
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

            request.onsuccess = () =>
                resolve(request.result);

            request.onerror = () =>
                reject(request.error);
        });
    }

    async function iegutIeradumu(id) {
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

            request.onsuccess = () =>
                resolve(request.result ?? null);

            request.onerror = () =>
                reject(request.error);
        });
    }

    async function saglabatIeradumu(ieradums) {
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

    async function saglabatIeradumuUnIzmainu(
        ieradums,
        izmaina
    ) {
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

    async function aizvietotIeradumus(ieradumi) {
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

            store.clear();

            for (const ieradums of ieradumi) {
                store.put(ieradums);
            }

            transaction.oncomplete = () =>
                resolve();

            transaction.onerror = () =>
                reject(transaction.error);
        });
    }

    async function iegutGaidosasIzmainas() {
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

            request.onsuccess = () =>
                resolve(request.result);

            request.onerror = () =>
                reject(request.error);
        });
    }

    async function pievienotGaidosuIzmainu(
        izmaina
    ) {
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

    async function nonemtGaidosuIzmainu(id) {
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

            store.delete(id);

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