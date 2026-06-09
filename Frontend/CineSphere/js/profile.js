const token = localStorage.getItem("token");
const user = JSON.parse(localStorage.getItem("user"));

const adminLink = document.getElementById("adminLink");
const logoutBtn = document.getElementById("logoutBtn");

const profileUsername = document.getElementById("profileUsername");
const profileEmail = document.getElementById("profileEmail");
const profileRole = document.getElementById("profileRole");
const profileBio = document.getElementById("profileBio");

const profileForm = document.getElementById("profileForm");
const profileMessage = document.getElementById("profileMessage");

const favoritesGrid = document.getElementById("favoritesGrid");
const wantToWatchGrid = document.getElementById("wantToWatchGrid");
const watchedGrid = document.getElementById("watchedGrid");

const followersCount = document.getElementById("followersCount");
const followingCount = document.getElementById("followingCount");
const reviewsCount = document.getElementById("reviewsCount");

if (!token || !user) {
    window.location.href = "login.html";
}

if (user && user.role === "Admin") {
    adminLink.classList.remove("hidden");
}

logoutBtn.addEventListener("click", function () {
    localStorage.removeItem("token");
    localStorage.removeItem("user");
    window.location.href = "login.html";
});

async function loadProfile() {
    const response = await fetch(`${API_BASE_URL}/Users/${user.id}`);
    const profile = await response.json();

    profileUsername.textContent = profile.username;
    profileEmail.textContent = profile.email;
    profileRole.textContent = `Rol: ${profile.role}`;
    profileBio.textContent = profile.bio || "Bio eklenmemiş.";

    document.getElementById("username").value = profile.username;
    document.getElementById("bio").value = profile.bio || "";
    document.getElementById("profileImageUrl").value = profile.profileImageUrl || "";
}

profileForm.addEventListener("submit", async function (event) {
    event.preventDefault();

    const response = await fetch(`${API_BASE_URL}/Users/${user.id}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${token}`
        },
        body: JSON.stringify({
            username: document.getElementById("username").value,
            bio: document.getElementById("bio").value,
            profileImageUrl: document.getElementById("profileImageUrl").value
        })
    });

    const data = await response.text();

    profileMessage.textContent = data;
    profileMessage.className = response.ok ? "message success" : "message error";

    if (response.ok) {
        await loadProfile();
    }
});

function renderMovieList(container, movies) {
    container.innerHTML = "";

    if (!movies.length) {
        container.innerHTML = "<p>Liste boş.</p>";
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
                <strong>IMDb: ${movie.imdbRating || "-"}</strong>
                <a href="movie-detail.html?id=${movie.id}">Detay</a>
            </div>
        `;

        container.appendChild(card);
    });
}

async function loadFavorites() {
    const response = await fetch(`${API_BASE_URL}/Favorites/user/${user.id}`);
    const movies = await response.json();

    renderMovieList(favoritesGrid, movies);
}

async function loadWatchlists() {
    const wantResponse = await fetch(`${API_BASE_URL}/Watchlists/user/${user.id}/status/WantToWatch`);
    const wantMovies = await wantResponse.json();

    const watchedResponse = await fetch(`${API_BASE_URL}/Watchlists/user/${user.id}/status/Watched`);
    const watchedMovies = await watchedResponse.json();

    renderMovieList(wantToWatchGrid, wantMovies);
    renderMovieList(watchedGrid, watchedMovies);
}

async function loadStats() {
    const response = await fetch(`${API_BASE_URL}/Users/${user.id}/stats`);
    const stats = await response.json();

    followersCount.textContent = `${stats.followersCount} takipçi`;
    followingCount.textContent = `${stats.followingCount} takip edilen`;
    reviewsCount.textContent = `${stats.reviewsCount} inceleme`;
}

loadProfile();
loadFavorites();
loadWatchlists();
loadStats();