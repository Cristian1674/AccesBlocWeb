

document.addEventListener('DOMContentLoaded', function () {

    //  Navbar Scroll 
    const navbar = document.getElementById('navbar');
    if (navbar) {
        window.addEventListener('scroll', function () {
            if (window.scrollY > 50) {
                navbar.classList.add('scrolled');
            } else {
                navbar.classList.remove('scrolled');
            }
        });
    }

    // Mobile Nav Toggle 
    const navToggle = document.getElementById('navToggle');
    const navMenu = document.getElementById('navMenu');

    if (navToggle && navMenu) {
        navToggle.addEventListener('click', function () {
            navMenu.classList.toggle('open');
        });

        // Închide menu la click pe link
        navMenu.querySelectorAll('.nav-link').forEach(function (link) {
            link.addEventListener('click', function () {
                navMenu.classList.remove('open');
            });
        });
    }

    
    document.querySelectorAll('.dropdown').forEach(function (dropdown) {
        dropdown.addEventListener('click', function (e) {
            if (window.innerWidth <= 768) {
                dropdown.classList.toggle('open');
            }
        });
    });

    
    const currentPath = window.location.pathname;
    document.querySelectorAll('.nav-link').forEach(function (link) {
        const href = link.getAttribute('href');
        if (href && currentPath === href) {
            link.style.color = 'var(--primary)';
            link.style.fontWeight = '700';
        }
    });

    //  Portfolio Filter 
    const filterBtns = document.querySelectorAll('.filter-btn');
    const portfolioItems = document.querySelectorAll('.portfolio-item');

    if (filterBtns.length > 0) {
        filterBtns.forEach(function (btn) {
            btn.addEventListener('click', function () {
                // Actualizează butonul activ
                filterBtns.forEach(function (b) { b.classList.remove('active'); });
                btn.classList.add('active');

                const filter = btn.getAttribute('data-filter');

                portfolioItems.forEach(function (item) {
                    if (filter === 'all' || item.getAttribute('data-cat') === filter) {
                        item.style.display = 'block';
                        item.style.animation = 'fadeIn 0.4s ease';
                    } else {
                        item.style.display = 'none';
                    }
                });
            });
        });
    }

    
    const animateEls = document.querySelectorAll(
        '.service-card, .project-card, .portfolio-item, .value-card, .team-card, .cert-card, .testimonial-card, .about-point, .sdf-item'
    );

    if ('IntersectionObserver' in window && animateEls.length > 0) {
        const observer = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    entry.target.style.opacity = '1';
                    entry.target.style.transform = 'translateY(0)';
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.1, rootMargin: '0px 0px -40px 0px' });

        animateEls.forEach(function (el, index) {
            el.style.opacity = '0';
            el.style.transform = 'translateY(30px)';
            el.style.transition = 'opacity 0.5s ease ' + (index % 4 * 0.1) + 's, transform 0.5s ease ' + (index % 4 * 0.1) + 's';
            observer.observe(el);
        });
    }

    //  Smooth scroll pentru anchor links 
    document.querySelectorAll('a[href*="#"]').forEach(function (anchor) {
        anchor.addEventListener('click', function (e) {
            const href = this.getAttribute('href');
            if (href.includes('#') && href.startsWith('/')) return; // link extern cu fragment

            const hash = href.split('#')[1];
            if (!hash) return;

            const target = document.getElementById(hash);
            if (target) {
                e.preventDefault();
                const offset = 80; // înălțimea navbar
                const top = target.getBoundingClientRect().top + window.scrollY - offset;
                window.scrollTo({ top: top, behavior: 'smooth' });
            }
        });
    });
});

// CSS keyframe pentru fade-in
const style = document.createElement('style');
style.textContent = `
    @keyframes fadeIn {
        from { opacity: 0; transform: translateY(20px); }
        to { opacity: 1; transform: translateY(0); }
    }
`;
document.head.appendChild(style);
