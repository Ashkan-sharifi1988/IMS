import React from "react";
import AppNavbar from "./Navbar"; // The Navbar component
import Sidebar from "./Sidebar"; // The reusable Sidebar component
import "../assets/css/layout.css"; // Add custom CSS for layout styling

const Layout = ({ children, sidebarItems, title, onLogout }) => {
  return (
    <div className="layout">
      <AppNavbar onLogout={onLogout} /> {/* Navbar at the top */}
      <div className="layout-content">
        <Sidebar items={sidebarItems} title={title} onLogout={onLogout} /> {/* Sidebar on the left */}
        <div className="main-content">{children}</div> {/* Page-specific content */}
      </div>
    </div>
  );
};

export default Layout;
