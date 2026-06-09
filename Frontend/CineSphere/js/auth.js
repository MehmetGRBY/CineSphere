const loginForm = document.getElementById("loginForm");
const loginMessage = document.getElementById("loginMessage");

if (loginForm) {
    loginForm.addEventListener("submit", async function (event) {
        event.preventDefault();

        const email = document.getElementById("email").value;
        const password = document.getElementById("password").value;

        try {
            const response = await fetch(`${API_BASE_URL}/Auth/login`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    email: email,
                    password: password
                })
            });

            const data = await response.json();

            if (!response.ok) {
                loginMessage.textContent = data;
                loginMessage.className = "message error";
                return;
            }

            localStorage.setItem("token", data.token);
            localStorage.setItem("user", JSON.stringify(data.user));

            loginMessage.textContent = "Giriş başarılı. Yönlendiriliyorsun...";
            loginMessage.className = "message success";

            setTimeout(() => {
                window.location.href = "movies.html";
            }, 800);
        } catch (error) {
            loginMessage.textContent = "Sunucuya bağlanırken hata oluştu.";
            loginMessage.className = "message error";
        }
    });
}

const registerForm = document.getElementById("registerForm");
const registerMessage = document.getElementById("registerMessage");

if (registerForm) {
    registerForm.addEventListener("submit", async function (event) {
        event.preventDefault();

        const username = document.getElementById("username").value;
        const email = document.getElementById("email").value;
        const password = document.getElementById("password").value;

        try {
            const response = await fetch(`${API_BASE_URL}/Auth/register`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    username: username,
                    email: email,
                    password: password
                })
            });

            const data = await response.text();

            if (!response.ok) {
                registerMessage.textContent = data;
                registerMessage.className = "message error";
                return;
            }

            registerMessage.textContent = "Kayıt başarılı. Giriş sayfasına yönlendiriliyorsun...";
            registerMessage.className = "message success";

            setTimeout(() => {
                window.location.href = "login.html";
            }, 1000);
        } catch (error) {
            registerMessage.textContent = "Sunucuya bağlanırken hata oluştu.";
            registerMessage.className = "message error";
        }
    });
}