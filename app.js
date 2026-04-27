document.addEventListener('DOMContentLoaded', () => {
    const memoInput = document.getElementById('memo-input');
    const addBtn = document.getElementById('add-btn');
    const memosContainer = document.getElementById('memos-container');

    // Load memos from local storage
    let memos = JSON.parse(localStorage.getItem('memos')) || [];

    // Render initial memos
    renderMemos();

    // Add memo event
    addBtn.addEventListener('click', addMemo);

    // Allow adding with Ctrl+Enter
    memoInput.addEventListener('keydown', (e) => {
        if (e.ctrlKey && e.key === 'Enter') {
            addMemo();
        }
    });

    function addMemo() {
        const content = memoInput.value.trim();
        
        if (!content) {
            // Optional: Add a shake animation for empty input feedback
            memoInput.style.animation = 'none';
            memoInput.offsetHeight; /* trigger reflow */
            memoInput.style.animation = 'shake 0.4s ease-in-out';
            return;
        }

        const newMemo = {
            id: Date.now().toString(),
            content: content,
            createdAt: new Date().toISOString()
        };

        // Add to beginning of array
        memos.unshift(newMemo);
        saveMemos();
        
        // Clear input
        memoInput.value = '';
        
        // Re-render
        renderMemos();
    }

    function deleteMemo(id) {
        // Find the element to animate out
        const cardElement = document.querySelector(`[data-id="${id}"]`);
        
        if (cardElement) {
            cardElement.style.animation = 'fadeOut 0.3s ease forwards';
            
            // Wait for animation to finish before removing from array and DOM
            setTimeout(() => {
                memos = memos.filter(memo => memo.id !== id);
                saveMemos();
                renderMemos();
            }, 300);
        } else {
            memos = memos.filter(memo => memo.id !== id);
            saveMemos();
            renderMemos();
        }
    }

    function saveMemos() {
        localStorage.setItem('memos', JSON.stringify(memos));
    }

    function renderMemos() {
        memosContainer.innerHTML = '';
        
        if (memos.length === 0) {
            memosContainer.innerHTML = `
                <div style="text-align: center; color: var(--text-secondary); padding: 2rem; background: var(--glass-bg); border-radius: 16px; border: 1px solid var(--glass-border);">
                    No memos yet. Add your first memo above!
                </div>
            `;
            return;
        }

        memos.forEach(memo => {
            const card = document.createElement('div');
            card.className = 'memo-card';
            card.dataset.id = memo.id;

            // Format date nicely
            const date = new Date(memo.createdAt);
            const formattedDate = new Intl.DateTimeFormat('ko-KR', {
                year: 'numeric', month: 'short', day: 'numeric', 
                hour: '2-digit', minute: '2-digit'
            }).format(date);

            // Create content elements safely to avoid XSS
            const contentDiv = document.createElement('div');
            contentDiv.className = 'memo-content';
            contentDiv.textContent = memo.content;

            const footerDiv = document.createElement('div');
            footerDiv.className = 'memo-footer';

            const dateSpan = document.createElement('span');
            dateSpan.textContent = formattedDate;

            const deleteBtn = document.createElement('button');
            deleteBtn.className = 'delete-btn';
            deleteBtn.innerHTML = `
                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="margin-right: 4px; vertical-align: middle;"><polyline points="3 6 5 6 21 6"></polyline><path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path></svg>
                Delete
            `;
            
            deleteBtn.addEventListener('click', () => deleteMemo(memo.id));

            footerDiv.appendChild(dateSpan);
            footerDiv.appendChild(deleteBtn);

            card.appendChild(contentDiv);
            card.appendChild(footerDiv);

            memosContainer.appendChild(card);
        });
    }

    // Add shake animation to document styles dynamically for input validation
    const style = document.createElement('style');
    style.textContent = `
        @keyframes shake {
            0%, 100% { transform: translateX(0); }
            25% { transform: translateX(-5px); }
            50% { transform: translateX(5px); }
            75% { transform: translateX(-5px); }
        }
    `;
    document.head.appendChild(style);
});
