#!/usr/bin/env bash
mkdir -p sonuc
adb install -r ZAAAA.apk 2>&1 | tee sonuc/kurulum.txt
PKG=$(adb shell pm list packages -3 | head -1 | cut -d: -f2 | tr -d '\r')
echo "paket: $PKG"
adb shell settings put secure immersive_mode_confirmations confirmed
adb logcat -c
adb shell monkey -p "$PKG" -c android.intent.category.LAUNCHER 1
IFS=';' read -ra ADIMLAR <<< "$STEPS"
for a in "${ADIMLAR[@]}"; do
  read -r cmd p1 p2 p3 <<< "$a"
  case "$cmd" in
    wait) sleep "$p1" ;;
    shot) adb exec-out screencap -p > "sonuc/$p1.png" ;;
    tap)  adb shell input tap "$p1" "$p2" ;;
    hold) adb shell input swipe "$p1" "$p2" "$p1" "$p2" "$p3" ;;
  esac
  echo "adim: $a ($(adb shell pidof "$PKG" | tr -d '\r'))"
done
adb logcat -d -v brief > sonuc/logcat.txt
grep -E "Unity|AndroidRuntime|DEBUG|FATAL|Exception" sonuc/logcat.txt > sonuc/unity.txt
exit 0
