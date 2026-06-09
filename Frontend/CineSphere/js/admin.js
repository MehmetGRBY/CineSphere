const token = localStorage.getItem("token");
const user = JSON.parse(localStorage.getItem("user"));

const logoutBtn = document.getElementById("logoutBtn");
const dashboardGrid = document.getElementById("dashboardGrid");
const usersList = document.getElementById("usersList");
const movieForm = document.getElementById("movieForm");
const movieMessage = document.getElementById("movieMessage");
const reviewsAdminList = document.getElementById("reviewsAdminList");
const commentsAdminList = document.getElementById("commentsAdminList");

if (!token || !user) {
    window.location.href = "login.html";
}

if (user.role !== "Admin") {
    window.location.href = "index.html";
}

logoutBtn.addEventListener("click", function () {
    localStorage.removeItem("token");
    localStorage.removeItem("user");
    window.location.href = "login.html";
});

function authHeaders() {
    return {
        "Content-Type": "application/json",
        "Authorization": `Bearer ${token}`
    };
}

async function loadDashboard() {
    const response = await fetch(`${API_BASE_URL}/Admin/dashboard`, {
        headers: authHeaders()
    });

    const data = await response.json();

    dashboardGrid.innerHTML = `
        <article><strong>${data.totalUsers}</strong><span>Kullanıcı</span></article>
        <article><strong>${data.totalMovies}</strong><span>Film/Dizi</span></article>
        <article><strong>${data.totalReviews}</strong><span>İnceleme</span></article>
        <article><strong>${data.totalComments}</strong><span>Yorum</span></article>
        <article><strong>${data.totalFavorites}</strong><span>Favori</span></article>
        <article><strong>${data.totalFollows}</strong><span>Takip</span></article>
    `;
}

async function loadUsers() {
    const response = await fetch(`${API_BASE_URL}/Admin/users`, {
        headers: authHeaders()
    });

    const users = await response.json();
    usersList.innerHTML = "";

    users.forEach(item => {
        const row = document.createElement("div");
        row.className = "admin-row";

        row.innerHTML = `
            <div>
                <strong>${item.username}</strong>
                <p>${item.email} • ${item.role}</p>
            </div>
            <select data-user-id="${item.id}">
                <option value="User" ${item.role === "User" ? "selected" : ""}>User</option>
                <option value="Admin" ${item.role === "Admin" ? "selected" : ""}>Admin</option>
            </select>
        `;

        const select = row.querySelector("select");
        select.addEventListener("change", async function () {
            await updateUserRole(item.id, select.value);
        });

        usersList.appendChild(row);
    });
}

async function updateUserRole(id, role) {
    await fetch(`${API_BASE_URL}/Admin/users/${id}/role`, {
        method: "PUT",
        headers: authHeaders(),
        body: JSON.stringify({ role })
    });

    loadUsers();
}

movieForm.addEventListener("submit", async function (event) {
    event.preventDefault();

    const response = await fetch(`${API_BASE_URL}/Admin/movies`, {
        method: "POST",
        headers: authHeaders(),
        body: JSON.stringify({
            title: document.getElementById("movieTitle").value,
            description: document.getElementById("movieDescription").value,
            releaseYear: Number(document.getElementById("movieYear").value) || null,
            posterUrl: document.getElementById("moviePoster").value || null,
            type: document.getElementById("movieType").value,
            genre: document.getElementById("movieGenre").value || null,
            director: document.getElementById("movieDirector").value || null,
            mainCast: document.getElementById("movieCast").value || null,
            imdbRating: Number(document.getElementById("movieRating").value) || null,
            imdbUrl: document.getElementById("movieImdbUrl").value || null
        })
    });

    const data = await response.text();

    movieMessage.textContent = data;
    movieMessage.className = response.ok ? "message success" : "message error";

    if (response.ok) {
        movieForm.reset();
        loadDashboard();
    }
});

async function loadReviews() {
    const response = await fetch(`${API_BASE_URL}/Admin/reviews`, {
        headers: authHeaders()
    });

    const reviews = await response.json();
    reviewsAdminList.innerHTML = "";

    reviews.forEach(review => {
        const row = document.createElement("div");
        row.className = "admin-row";

        row.innerHTML = `
            <div>
                <strong>${review.movieTitle}</strong>
                <p>${review.username} • ${review.rating}/10</p>
                <p>${review.reviewText || ""}</p>
            </div>
            <div class="admin-actions">
                <button onclick="hideReview(${review.id})">Gizle</button>
                <button class="secondary-btn" onclick="restoreReview(${review.id})">Geri Aç</button>
            </div>
        `;

        reviewsAdminList.appendChild(row);
    });
}

async function hideReview(id) {
    await fetch(`${API_BASE_URL}/Admin/reviews/${id}/hide`, {
        method: "PUT",
        headers: authHeaders()
    });

    loadReviews();
}

async function restoreReview(id) {
    await fetch(`${API_BASE_URL}/Admin/reviews/${id}/restore`, {
        method: "PUT",
        headers: authHeaders()
    });

    loadReviews();
}

async function loadComments() {
    const response = await fetch(`${API_BASE_URL}/Admin/comments`, {
        headers: authHeaders()
    });

    const comments = await response.json();
    commentsAdminList.innerHTML = "";

    comments.forEach(comment => {
        const row = document.createElement("div");
        row.className = "admin-row";

        row.innerHTML = `
            <div>
                <strong>${comment.username}</strong>
                <p>${comment.commentText}</p>
            </div>
            <div class="admin-actions">
                <button onclick="hideComment(${comment.id})">Gizle</button>
                <button class="secondary-btn" onclick="restoreComment(${comment.id})">Geri Aç</button>
            </div>
        `;

        commentsAdminList.appendChild(row);
    });
}

async function hideComment(id) {
    await fetch(`${API_BASE_URL}/Admin/comments/${id}/hide`, {
        method: "PUT",
        headers: authHeaders()
    });

    loadComments();
}

async function restoreComment(id) {
    await fetch(`${API_BASE_URL}/Admin/comments/${id}/restore`, {
        method: "PUT",
        headers: authHeaders()
    });

    loadComments();
}

loadDashboard();
loadUsers();
loadReviews();
loadComments();