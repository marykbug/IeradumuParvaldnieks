window.authStorage = {
    // Saglabā lietotāja autentifikācijas datus
    saveAuth: function (authData) {
        const dati = {
            token: authData.token ?? authData.Token,
            userId: authData.lietotajsId ?? authData.LietotajsId,
            username: authData.lietotajvards ?? authData.Lietotajvards,
            expiresAt: authData.derigsLidz ?? authData.DerigsLidz
        }
            ;

        localStorage.setItem(
            "ieradumu_auth",
            JSON.stringify(dati)
        );
    },

    // Iegūst saglabātos autentifikācijas datus
    getAuth: function () {
        const dati = localStorage.getItem("ieradumu_auth");

        if (!dati) {
            return null;
        }

        try {
            const saglabatie = JSON.parse(dati);

            return {
                token: saglabatie.token,
                lietotajsId: saglabatie.userId,
                lietotajvards: saglabatie.username,
                derigsLidz: saglabatie.expiresAt
            };
        }
        catch {
            return null;
        }
    },

    // Pārbauda, vai autentifikācijas sesija ir derīga
    isSessionValid: function () {
        const dati = this.getAuth();

        if (!dati || !dati.token || !dati.lietotajsId) {
            return false;
        }

        const derigsLidz = Date.parse(dati.derigsLidz);

        return Number.isFinite(derigsLidz)
            && derigsLidz > Date.now();
    },

    // Dzēš autentifikācijas datus
    clearAuth: function () {
        localStorage.removeItem("ieradumu_auth");
    }
};
