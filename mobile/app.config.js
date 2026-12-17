/**
 * app.json'a ek: SHARE_HOST verilirse (ör. "randevu.alanadiniz.com") o adresteki /i/<No>
 * bağlantıları tarayıcı yerine uygulamada açılır. Yeni derleme gerektirir.
 * API'deki karşılığı: appsettings.json → Share.
 */
module.exports = ({ config }) => {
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
