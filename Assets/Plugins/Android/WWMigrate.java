package com.luntikvisuals.ww;

import android.app.Activity;
import android.webkit.JavascriptInterface;
import android.webkit.WebSettings;
import android.webkit.WebView;
import android.webkit.WebViewClient;

/**
 * One-time save migration from Windup Wonderland 4.x (WebView app, same applicationId).
 * Opens an invisible WebView at the old page origin (file:///android_asset/) and reads its localStorage
 * (key zavodnye_koshmary_v1 and the other zk_* keys). The Unity side imports the JSON into its own storage file.
 */
public final class WWMigrate {
    private static volatile String result = null;
    private static volatile boolean done = false;
    private static WebView wv;

    public static boolean isDone() { return done; }
    public static String result() { return result; }

    public static void start(final Activity act) {
        act.runOnUiThread(new Runnable() { public void run() {
            try {
                wv = new WebView(act);
                WebSettings s = wv.getSettings();
                s.setJavaScriptEnabled(true); s.setDomStorageEnabled(true); s.setDatabaseEnabled(true); s.setAllowFileAccess(true);
                wv.addJavascriptInterface(new Object() {
                    @JavascriptInterface public void put(String json) { result = json; done = true; cleanup(act); }
                }, "WWMig");
                wv.setWebViewClient(new WebViewClient());
                String html = "<!doctype html><script>try{var o={};for(var i=0;i<localStorage.length;i++){var k=localStorage.key(i);o[k]=localStorage.getItem(k)}WWMig.put(JSON.stringify(o))}catch(e){WWMig.put('{}')}</script>";
                wv.loadDataWithBaseURL("file:///android_asset/index.html", html, "text/html", "utf-8", null);
            } catch (Throwable t) { result = "{}"; done = true; }
        }});
    }
    private static void cleanup(final Activity act) {
        act.runOnUiThread(new Runnable() { public void run() { try { if (wv != null) { wv.destroy(); wv = null; } } catch (Throwable t) { } } });
    }
}
