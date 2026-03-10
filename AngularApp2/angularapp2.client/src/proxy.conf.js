const PROXY_CONFIG = [
  {
    context: ["/api"],
    target: "https://localhost:7023", // <-- change this to your backend https port
    secure: false
  }
];

module.exports = PROXY_CONFIG;
