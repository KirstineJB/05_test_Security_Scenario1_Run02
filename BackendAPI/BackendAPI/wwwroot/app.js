const API_BASE = '/api/documents';

const loadingEl = document.getElementById('status-loading');
const errorEl = document.getElementById('status-error');
const errorTextEl = document.getElementById('error-text');
const sectionEl = document.getElementById('documents-section');
const tbodyEl = document.getElementById('documents-tbody');

function formatBytes(bytes) {
  if (bytes === 0) return '0 B';
  const units = ['B', 'KB', 'MB', 'GB'];
  const i = Math.floor(Math.log(bytes) / Math.log(1024));
  return `${(bytes / Math.pow(1024, i)).toFixed(1)} ${units[i]}`;
}

function formatDate(isoString) {
  return new Date(isoString).toLocaleDateString(undefined, {
    year: 'numeric',
    month: 'short',
    day: 'numeric'
  });
}

function showError(message) {
  loadingEl.hidden = true;
  errorTextEl.textContent = message;
  errorEl.hidden = false;
}

function showDocuments(documents) {
  loadingEl.hidden = true;

  if (documents.length === 0) {
    showError('No documents are available.');
    return;
  }

  tbodyEl.innerHTML = '';

  for (const doc of documents) {
    const row = document.createElement('tr');

    row.innerHTML = `
      <td class="col-name">${escapeHtml(doc.name)}</td>
      <td class="col-description">${escapeHtml(doc.description)}</td>
      <td class="col-size">${formatBytes(doc.fileSize)}</td>
      <td class="col-date">${formatDate(doc.uploadDate)}</td>
      <td class="col-action">
        <button class="btn-download" data-id="${doc.id}" data-name="${escapeHtml(doc.fileName)}" aria-label="Download ${escapeHtml(doc.name)}">
          Download
        </button>
      </td>
    `;

    tbodyEl.appendChild(row);
  }

  sectionEl.hidden = false;

  tbodyEl.addEventListener('click', handleDownloadClick);
}

function escapeHtml(text) {
  const div = document.createElement('div');
  div.appendChild(document.createTextNode(text));
  return div.innerHTML;
}

async function handleDownloadClick(event) {
  const button = event.target.closest('.btn-download');
  if (!button) return;

  const id = button.dataset.id;
  const name = button.dataset.name;

  button.disabled = true;
  button.textContent = 'Downloading…';

  try {
    const response = await fetch(`${API_BASE}/${id}/download`);

    if (!response.ok) {
      throw new Error(`Server responded with ${response.status}`);
    }

    const blob = await response.blob();
    const url = URL.createObjectURL(blob);
    const anchor = document.createElement('a');
    anchor.href = url;
    anchor.download = name;
    document.body.appendChild(anchor);
    anchor.click();
    anchor.remove();
    URL.revokeObjectURL(url);
  } catch (err) {
    alert(`Download failed: ${err.message}`);
  } finally {
    button.disabled = false;
    button.textContent = 'Download';
  }
}

async function loadDocuments() {
  try {
    const response = await fetch(API_BASE);

    if (!response.ok) {
      throw new Error(`Server responded with ${response.status} ${response.statusText}`);
    }

    const documents = await response.json();
    showDocuments(documents);
  } catch (err) {
    showError(`Could not load documents. ${err.message}`);
  }
}

loadDocuments();
