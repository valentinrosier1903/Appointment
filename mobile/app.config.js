const fs = require('fs');
const path = require('path');

/**
 * app.json'a ek: SHARE_HOST verilirse (ör. "randevu.alanadiniz.com") o adresteki /i/<No>
 * bağlantıları tarayıcı yerine uygulamada açılır. Yeni derleme gerektirir.
 * API'deki karşılığı: appsettings.json → Share.
 *
 * google-services.json (Firebase) bu klasöre konursa Android'de uygulama kapalıyken de bildirim gelir.
 */
module.exports = ({ config: base }) => {
  const hasFirebase = fs.existsSync(path.join(__dirname, 'google-services.json'));
  const config = hasFirebase ? { ...base, android: { ...base.android, googleServicesFile: './google-services.json' } } : base;
  const host = process.env.SHARE_HOST;
  if (!host) return config;
  return {
    ...config,
    ios: { ...config.ios, associatedDomains: [`applinks:${host}`] },
    android: {
      ...config.android,
      intentFilters: [
        { action: 'VIEW', autoVerify: true, data: [{ scheme: 'https', host, pathPrefix: '/i/' }], category: ['BROWSABLE', 'DEFAULT'] },
      ],
    },
  };
};
