// 🍸 Virtual Bar — VRChat Instance Launcher ✨

const worldIdInput    = document.getElementById('world-id');
const instanceTypeEl  = document.getElementById('instance-type');
const regionEl        = document.getElementById('region');
const instanceIdInput = document.getElementById('instance-id');
const userIdInput     = document.getElementById('user-id');
const previewEl       = document.getElementById('instance-preview');
const copyBtn         = document.getElementById('copy-btn');
const launchBtn       = document.getElementById('launch-btn');

// Listen for changes on any input
[worldIdInput, instanceTypeEl, regionEl, instanceIdInput, userIdInput].forEach(el => {
  el.addEventListener('input', updatePreview);
});

function generateInstanceId() {
  const id = Math.floor(10000 + Math.random() * 90000);
  instanceIdInput.value = id;
  updatePreview();
}

function buildInstanceString() {
  const worldId      = worldIdInput.value.trim();
  const instanceType = instanceTypeEl.value;
  const region       = regionEl.value;
  const instanceId   = instanceIdInput.value.trim() || Math.floor(10000 + Math.random() * 90000);
  const userId       = userIdInput.value.trim();

  if (!worldId) return null;

  // Private instance types need an owner tag
  const privateTypes = ['friends+', 'friends', 'invite+', 'invite', 'group', 'groupPublic'];
  const needsOwner   = privateTypes.includes(instanceType);

  let instanceTag = `${instanceId}`;

  // Build the instance qualifier based on type
  switch (instanceType) {
    case 'public':
      instanceTag += `~region(${region})`;
      break;
    case 'friends+':
      instanceTag += `~hidden(${userId || 'usr_YOUR_ID'})~region(${region})~nonce(${randomNonce()})`;
      break;
    case 'friends':
      instanceTag += `~friends(${userId || 'usr_YOUR_ID'})~region(${region})~nonce(${randomNonce()})`;
      break;
    case 'invite+':
      instanceTag += `~private(${userId || 'usr_YOUR_ID'})~canRequestInvite~region(${region})~nonce(${randomNonce()})`;
      break;
    case 'invite':
      instanceTag += `~private(${userId || 'usr_YOUR_ID'})~region(${region})~nonce(${randomNonce()})`;
      break;
    case 'group':
      instanceTag += `~group(grp_GROUP_ID)~groupAccessType(members)~region(${region})~nonce(${randomNonce()})`;
      break;
    case 'groupPublic':
      instanceTag += `~group(grp_GROUP_ID)~groupAccessType(public)~region(${region})~nonce(${randomNonce()})`;
      break;
  }

  return `${worldId}:${instanceTag}`;
}

function randomNonce() {
  return [...crypto.getRandomValues(new Uint8Array(16))]
    .map(b => b.toString(16).padStart(2, '0'))
    .join('');
}

// Stable nonce per session so preview doesn't flicker
const sessionNonce = randomNonce();

function buildInstanceStringStable() {
  const worldId      = worldIdInput.value.trim();
  const instanceType = instanceTypeEl.value;
  const region       = regionEl.value;
  const instanceId   = instanceIdInput.value.trim() || '?????';
  const userId       = userIdInput.value.trim();

  if (!worldId) return null;

  let instanceTag = `${instanceId}`;

  switch (instanceType) {
    case 'public':
      instanceTag += `~region(${region})`;
      break;
    case 'friends+':
      instanceTag += `~hidden(${userId || 'usr_YOUR_ID'})~region(${region})~nonce(${sessionNonce})`;
      break;
    case 'friends':
      instanceTag += `~friends(${userId || 'usr_YOUR_ID'})~region(${region})~nonce(${sessionNonce})`;
      break;
    case 'invite+':
      instanceTag += `~private(${userId || 'usr_YOUR_ID'})~canRequestInvite~region(${region})~nonce(${sessionNonce})`;
      break;
    case 'invite':
      instanceTag += `~private(${userId || 'usr_YOUR_ID'})~region(${region})~nonce(${sessionNonce})`;
      break;
    case 'group':
      instanceTag += `~group(grp_GROUP_ID)~groupAccessType(members)~region(${region})~nonce(${sessionNonce})`;
      break;
    case 'groupPublic':
      instanceTag += `~group(grp_GROUP_ID)~groupAccessType(public)~region(${region})~nonce(${sessionNonce})`;
      break;
  }

  return `${worldId}:${instanceTag}`;
}

function updatePreview() {
  const str = buildInstanceStringStable();

  if (!str) {
    previewEl.innerHTML = '<span class="placeholder">Fill in the fields above to preview your instance link</span>';
    copyBtn.disabled   = true;
    launchBtn.disabled = true;
    return;
  }

  previewEl.textContent = str;
  copyBtn.disabled      = false;
  launchBtn.disabled    = false;
}

function copyToClipboard() {
  const str = buildInstanceStringStable();
  if (!str) return;

  navigator.clipboard.writeText(str).then(() => {
    showToast('✅ Copied to clipboard!');
  });
}

function launchVRChat() {
  const str = buildInstanceString(); // fresh nonce on launch
  if (!str) return;

  const url = `vrchat://launch?ref=vrchat.com&id=${encodeURIComponent(str)}`;
  window.location.href = url;
  showToast('🚀 Launching VRChat…');
}

function resetForm() {
  worldIdInput.value   = '';
  instanceIdInput.value = '';
  userIdInput.value    = '';
  instanceTypeEl.value = 'public';
  regionEl.value       = 'us';
  updatePreview();
}

function showToast(msg) {
  const toast = document.getElementById('toast');
  toast.textContent = msg;
  toast.classList.add('show');
  setTimeout(() => toast.classList.remove('show'), 2500);
}
