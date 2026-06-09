const moviesGrid = document.getElementById("moviesGrid");
const moviesMessage = document.getElementById("moviesMessage");
const searchInput = document.getElementById("searchInput");
const typeFilter = document.getElementById("typeFilter");
const logoutBtn = document.getElementById("logoutBtn");
const adminLink = document.getElementById("adminLink");

const user = JSON.parse(localStorage.getItem("user"));

if (!localStorage.getItem("token")) {
    window.location.href = "login.html";
}

if (user && user.role === "Admin") {
    adminLink.classList.remove("hidden");
}

if (logoutBtn) {
    logoutBtn.addEventListener("click", function () {
        localStorage.removeItem("token");
        localStorage.removeItem("user");
        window.location.href = "login.html";
    });
}

async function loadMovies() {
    try {
        moviesMessage.textContent = "Yükleniyor...";

        const response = await fetch(`${API_BASE_URL}/Movies`);
        const movies = await response.json();

        renderMovies(movies);
        moviesMessage.textContent = "";
    } catch (error) {
        moviesMessage.textContent = "Filmler yüklenirken hata oluştu.";
        moviesMessage.className = "message error";
    }
}

function renderMovies(movies) {
    moviesGrid.innerHTML = "";

    if (!movies.length) {
        moviesMessage.textContent = "Sonuç bulunamadı.";
        return;
    }

    movies.forEach(movie => {
        const card = document.createElement("article");
        card.className = "movie-card";

        card.innerHTML = `
            <img src="${movie.posterUrl || 'https://via.placeholder.com/300x450?text=CineSphere'}" alt="${movie.title}">
            <div class="movie-card-body">
                <h3>${movie.title}</h3>
                <p>${movie.releaseYear || ""} • ${movie.type}</p>
                <p>${movie.genre || ""}</p>
                <strong>IMDb: ${movie.imdbRating || "-"}</strong>
                <a href="movie-detail.html?id=${movie.id}">Detay</a>
            </div>
        `;

        moviesGrid.appendChild(card);
    });
}

async function searchMovies() {
    const query = searchInput.value.trim();

    if (!query) {
        loadMovies();
        return;
    }

    try {
        const response = await fetch(`${API_BASE_URL}/Movies/search?query=${encodeURIComponent(query)}`);
        const movies = await response.json();

        renderMovies(movies);
    } catch (error) {
        moviesMessage.textContent = "Arama sırasında hata oluştu.";
        moviesMessage.className = "message error";
    }
}

async function filterByType() {
    const type = typeFilter.value;

    if (!type) {
        loadMovies();
        return;
    }

    try {
        const response = await fetch(`${API_BASE_URL}/Movies/type/${type}`);
        const movies = await response.json();

        renderMovies(movies);
    } catch (error) {
        moviesMessage.textContent = "Filtreleme sırasında hata oluştu.";
        moviesMessage.className = "message error";
    }
}

searchInput.addEventListener("input", function () {
    clearTimeout(window.searchTimer);

    window.searchTimer = setTimeout(() => {
        searchMovies();
    }, 400);
});

typeFilter.addEventListener("change", filterByType);

loadMovies();