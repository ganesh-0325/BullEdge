/* ============================================================
   BullEdge password UX: visibility toggle + strength feedback.
   UI ONLY. Nothing is stored, sent, or logged here.
   Server-side C# validation remains authoritative.
   ============================================================ */
(function () {
    'use strict';

    function each(list, fn) {
        for (var i = 0; i < list.length; i++) {
            fn(list[i], i);
        }
    }

    /* Tracks whether the user manually collapsed the requirements list,
       so auto-reveal on typing does not fight an explicit user choice.
       Reset whenever the password field becomes empty again. */
    var reqManualCollapse = false;

    /* Shows or hides the password-requirements checklist and keeps the
       toggle button (label, chevron direction) in sync for all users,
       including screen-reader users via aria-expanded. */
    function setReqList(open) {
        var list = document.querySelector('.js-be-req-list');
        var toggle = document.querySelector('.js-be-req-toggle');
        if (!list) return;
        list.hidden = !open;
        if (toggle) toggle.setAttribute('aria-expanded', open ? 'true' : 'false');
    }

    /* Toggles only the input type between password and text.
       The value is never touched, copied, or transmitted. */
    function wireToggles() {
        var buttons = document.querySelectorAll('.password-toggle');
        each(buttons, function (btn) {
            btn.addEventListener('click', function () {
                var wrap = btn.parentNode;
                if (!wrap || !wrap.querySelector) return;
                var input = wrap.querySelector('input');
                if (!input) return;
                input.type = (input.type === 'password') ? 'text' : 'password';
                var hiddenNow = input.type === 'password';
                var iconShow = btn.querySelector('.toggle-show');
                var iconHide = btn.querySelector('.toggle-hide');
                if (iconShow) iconShow.hidden = !hiddenNow;
                if (iconHide) iconHide.hidden = hiddenNow;
                btn.setAttribute('aria-label', hiddenNow ? 'Show password' : 'Hide password');
            });
        });
    }

    /* Wires the "Password requirements" toggle. A click records an explicit
       user choice; typing afterwards respects it until the field is cleared. */
    function wireReqToggle() {
        var toggle = document.querySelector('.js-be-req-toggle');
        if (!toggle) return;
        toggle.addEventListener('click', function () {
            var list = document.querySelector('.js-be-req-list');
            var willOpen = list ? list.hidden : false;
            reqManualCollapse = !willOpen;
            setReqList(willOpen);
        });
    }

    /* Scores the password against the same five rules the server enforces
       (length, upper, lower, digit, special). Short passwords are always
       Weak so users immediately see what is missing. */
    function scorePassword(value) {
        var v = value || '';
        var r = {
            length: v.length >= 8,
            upper: /[A-Z]/.test(v),
            lower: /[a-z]/.test(v),
            digit: /[0-9]/.test(v),
            special: /[^A-Za-z0-9]/.test(v)
        };
        var classes = (r.upper ? 1 : 0) + (r.lower ? 1 : 0) + (r.digit ? 1 : 0) + (r.special ? 1 : 0);
        var level = 0;
        var label = 'Enter a password';
        if (v.length > 0) {
            if (!r.length || classes <= 1) { level = 1; label = 'Weak'; }
            else if (classes === 2) { level = 2; label = 'Fair'; }
            else if (classes === 3) { level = 3; label = 'Good'; }
            else { level = 4; label = 'Strong'; }
        }
        r.level = level;
        r.label = label;
        return r;
    }

    var LEVEL_WIDTH = ['0%', '25%', '50%', '75%', '100%'];
    var LEVEL_CLASS = ['', 'is-weak', 'is-fair', 'is-good', 'is-strong'];

    /* Refreshes every live indicator from the current field values:
       auto-reveals the checklist on first input, paints the strength
       meter, checks each requirement, updates the match message and
       enables the submit button only when the whole form is valid. */
    function refreshRegister() {
        var pwd = document.querySelector('.js-be-password');
        if (!pwd) return;
        var r = scorePassword(pwd.value);

        /* Progressive disclosure: reveal requirements once typing starts,
           unless the user explicitly collapsed them. */
        if (pwd.value.length === 0) {
            reqManualCollapse = false;
            setReqList(false);
        } else if (!reqManualCollapse) {
            setReqList(true);
        }

        var meter = document.querySelector('.js-be-meter');
        if (meter) {
            meter.hidden = pwd.value.length === 0;
            var fill = meter.querySelector('.js-be-fill');
            var lab = meter.querySelector('.js-be-label');
            if (fill) {
                fill.style.width = LEVEL_WIDTH[r.level];
                fill.className = 'strength-fill js-be-fill ' + LEVEL_CLASS[r.level];
            }
            if (lab) lab.textContent = r.label;
        }

        var rules = document.querySelectorAll('.js-be-req');
        each(rules, function (li) {
            var rule = li.getAttribute('data-rule');
            if (rule && r[rule]) li.classList.add('met');
            else li.classList.remove('met');
        });

        var matchOk = false;
        var confirm = document.querySelector('.js-be-confirm');
        var match = document.querySelector('.js-be-match');
        if (match) {
            if (confirm && confirm.value.length > 0) {
                match.hidden = false;
                matchOk = (confirm.value === pwd.value);
                var txt = match.querySelector('.js-be-match-text');
                if (txt) txt.textContent = matchOk ? 'Passwords match' : 'Passwords do not match';
                if (matchOk) { match.classList.add('match-ok'); match.classList.remove('match-pending'); }
                else { match.classList.add('match-pending'); match.classList.remove('match-ok'); }
            } else {
                match.hidden = true;
            }
        }

        var btn = document.querySelector('.js-be-submit');
        if (btn) {
            var nameOk = false;
            var emailOk = false;
            var nameEl = document.querySelector('.js-be-name');
            if (nameEl && nameEl.value.replace(/^\s+|\s+$/g, '').length > 0) nameOk = true;
            var emailEl = document.querySelector('.js-be-email');
            if (emailEl && /^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(emailEl.value)) emailOk = true;
            btn.disabled = !(nameOk && emailOk && r.level === 4 && matchOk);
        }
    }

    function init() {
        wireToggles();
        wireReqToggle();
        var pwd = document.querySelector('.js-be-password');
        if (pwd) {
            pwd.addEventListener('input', refreshRegister);
            var confirm = document.querySelector('.js-be-confirm');
            if (confirm) confirm.addEventListener('input', refreshRegister);
            var nameEl = document.querySelector('.js-be-name');
            if (nameEl) nameEl.addEventListener('input', refreshRegister);
            var emailEl = document.querySelector('.js-be-email');
            if (emailEl) emailEl.addEventListener('input', refreshRegister);
            refreshRegister();
        }
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
