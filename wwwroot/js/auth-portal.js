document.addEventListener('DOMContentLoaded', () => {
  const stepTabs = document.querySelectorAll('[data-step-tab]');
  const stepPanels = document.querySelectorAll('[data-step-panel]');

  stepTabs.forEach((tab) => {
    tab.addEventListener('click', () => {
      const target = tab.getAttribute('data-step-tab');
      stepTabs.forEach((t) => t.classList.remove('active'));
      tab.classList.add('active');

      stepPanels.forEach((panel) => {
        const isMatch = panel.getAttribute('data-step-panel') === target;
        panel.classList.toggle('d-none', !isMatch);
      });
    });
  });

  document.querySelectorAll('[data-toggle-password]').forEach((btn) => {
    btn.addEventListener('click', () => {
      const targetId = btn.getAttribute('data-toggle-password');
      const input = targetId ? document.getElementById(targetId) : null;
      if (!input) return;

      const isPassword = input.getAttribute('type') === 'password';
      input.setAttribute('type', isPassword ? 'text' : 'password');
      const icon = btn.querySelector('i');
      if (icon) {
        icon.classList.toggle('bi-eye', !isPassword);
        icon.classList.toggle('bi-eye-slash', isPassword);
      }
    });
  });
});
