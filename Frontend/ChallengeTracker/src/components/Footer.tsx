export default function Footer() {
  return (
    <footer className="footer footer-center p-4 bg-base-200 text-base-content">
      <div>
        <p>© {new Date().getFullYear()} ChallengeTracker — Built with ❤️</p>
        <p className="text-sm">Test accounts: alice@example.com / Password123!</p>
      </div>
    </footer>
  );
}
