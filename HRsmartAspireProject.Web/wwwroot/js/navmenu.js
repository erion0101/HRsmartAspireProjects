// Pure JavaScript approach - works immediately without Blazor
(function() {
    function initNavMenu() {
        const hamburgerButton = document.getElementById('hamburger-button');
        const nav = document.querySelector('.nav');
        const backdrop = document.querySelector('.menu-backdrop');
        
        if (!hamburgerButton) {
            // Retry if button not found
            setTimeout(initNavMenu, 100);
            return;
        }
        
        // Remove any existing handlers
        const newButton = hamburgerButton.cloneNode(true);
        hamburgerButton.parentNode.replaceChild(newButton, hamburgerButton);
        
        // Add click handler
        newButton.addEventListener('click', function(e) {
            e.preventDefault();
            e.stopPropagation();
            
            // Toggle classes directly
            if (nav) {
                nav.classList.toggle('active');
            }
            newButton.classList.toggle('active');
            
            // Show/hide backdrop
            if (backdrop) {
                if (nav && nav.classList.contains('active')) {
                    backdrop.style.display = 'block';
                } else {
                    backdrop.style.display = 'none';
                }
            }
        });
        
        // Close menu when clicking backdrop
        if (backdrop) {
            backdrop.addEventListener('click', function() {
                if (nav) nav.classList.remove('active');
                newButton.classList.remove('active');
                backdrop.style.display = 'none';
            });
        }
        
        // Close menu when clicking nav links
        const navLinks = document.querySelectorAll('.nav-link');
        navLinks.forEach(link => {
            link.addEventListener('click', function() {
                if (window.innerWidth <= 768) {
                    if (nav) nav.classList.remove('active');
                    newButton.classList.remove('active');
                    if (backdrop) backdrop.style.display = 'none';
                }
            });
        });
        
        // Handle window resize
        let resizeTimer;
        window.addEventListener('resize', function() {
            clearTimeout(resizeTimer);
            resizeTimer = setTimeout(function() {
                if (window.innerWidth > 768) {
                    if (nav) nav.classList.remove('active');
                    newButton.classList.remove('active');
                    if (backdrop) backdrop.style.display = 'none';
                }
            }, 100);
        });
    }
    
    // Start when DOM is ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initNavMenu);
    } else {
        initNavMenu();
    }
    
    // Also watch for dynamic content
    const observer = new MutationObserver(function(mutations) {
        if (document.getElementById('hamburger-button') && !document.getElementById('hamburger-button').dataset.jsInitialized) {
            initNavMenu();
            document.getElementById('hamburger-button').dataset.jsInitialized = 'true';
        }
    });
    
    observer.observe(document.body, {
        childList: true,
        subtree: true
    });
})();

// Keep the Blazor interop function for compatibility
window.setupNavMenu = (dotNetRef) => {
    // This is now handled by the pure JS above, but keep for compatibility
};

