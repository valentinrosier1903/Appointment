import { useEffect, type RefObject } from 'react';
import { Platform } from 'react-native';

/**
 * Web'de yatay ScrollView'u fareyle sürükleyerek (ve tekerlekle) kaydırılabilir yapar.
 * Dokunmatik cihazlarda ve native'de kaydırma zaten çalıştığı için hiçbir şey yapmaz.
 */
export function useDragScroll(ref: RefObject<unknown>) {
  useEffect(() => {
    if (Platform.OS !== 'web') return;
    const node = (ref.current as { getScrollableNode?: () => HTMLElement } | null)?.getScrollableNode?.();
    if (!node) return;

    let down = false;
    let dragged = false;
    let startX = 0;
    let startLeft = 0;

    const onDown = (e: MouseEvent) => {
      if (e.button !== 0) return;
      down = true;
      dragged = false;
      startX = e.pageX;
      startLeft = node.scrollLeft;
    };
    const onMove = (e: MouseEvent) => {
      if (!down) return;
      const dx = e.pageX - startX;
      // Küçük el titremeleri tıklamayı bozmasın.
      if (!dragged && Math.abs(dx) > 5) {
        dragged = true;
        node.style.cursor = 'grabbing';
      }
      if (dragged) {
        node.scrollLeft = startLeft - dx;
        e.preventDefault();
      }
    };
    const onUp = () => {
      down = false;
      node.style.cursor = 'grab';
    };
    // Sürükleme bittiğinde altındaki öğe "tıklanmış" sayılmasın.
    const onClick = (e: MouseEvent) => {
      if (!dragged) return;
      dragged = false;
      e.stopPropagation();
      e.preventDefault();
    };
    // Dikey tekerlek, şerit o yönde hâlâ kayabiliyorsa yatay kaydırır; uçlarda sayfa kaymaya devam eder.
    const onWheel = (e: WheelEvent) => {
      if (Math.abs(e.deltaY) <= Math.abs(e.deltaX)) return;
      const max = node.scrollWidth - node.clientWidth;
      const canScroll = e.deltaY > 0 ? node.scrollLeft < max - 1 : node.scrollLeft > 0;
      if (!canScroll) return;
      node.scrollLeft += e.deltaY;
      e.preventDefault();
    };

    node.style.cursor = 'grab';
    node.style.userSelect = 'none';
    node.addEventListener('mousedown', onDown);
    node.addEventListener('click', onClick, true);
    node.addEventListener('wheel', onWheel, { passive: false });
    window.addEventListener('mousemove', onMove);
    window.addEventListener('mouseup', onUp);
    return () => {
      node.removeEventListener('mousedown', onDown);
      node.removeEventListener('click', onClick, true);
      node.removeEventListener('wheel', onWheel);
      window.removeEventListener('mousemove', onMove);
      window.removeEventListener('mouseup', onUp);
    };
  }, [ref]);
}
