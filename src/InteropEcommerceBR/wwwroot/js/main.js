// @ts-check

/** @typedef {{ id: number, name: string, price: number, currency: string, category: string, inStock: boolean }} Product */
/** @typedef {{ source: string, generatedAt?: string, data: Product[] }} FeaturedResponse */
/** @typedef {{ source: string, data: { total: number, inStock: number, outOfStock: number, updatedAt: string } }} InventoryResponse */
/** @typedef {{ source: string, data: { currency: string, min: number, max: number, average: number, updatedAt: string } }} PricingResponse */

(function () {
  const endpoints = {
    featured: "/api/v1/products/featured",
    inventory: "/api/v1/inventory/summary",
    pricing: "/api/v1/pricing/summary",
  };

  const state = {
    finished: 0,
    total: Object.keys(endpoints).length,
  };

  /**
   * @param {string} message
   * @param {boolean=} isError
   */
  function updateStatus(message, isError) {
    /** @type {HTMLElement | null} */
    const statusNode = document.getElementById("status");
    if (!statusNode) return;

    statusNode.textContent = message;
    statusNode.classList.toggle("error", Boolean(isError));
  }

  /**
   * @template T
   * @param {string} url
   * @param {(payload: T) => void} onSuccess
   * @param {(message: string) => void} onError
   */
  function requestJson(url, onSuccess, onError) {
    const xhr = new XMLHttpRequest();
    xhr.open("GET", url, true);
    xhr.setRequestHeader("Accept", "application/json");

    xhr.onreadystatechange = function () {
      if (xhr.readyState !== XMLHttpRequest.DONE) return;

      if (xhr.status >= 200 && xhr.status < 300) {
        try {
          /** @type {T} */
          const payload = JSON.parse(xhr.responseText);
          onSuccess(payload);
        } catch {
          onError("Resposta inválida de " + url);
        }
      } else {
        onError("Falha HTTP " + xhr.status + " em " + url);
      }

      state.finished += 1;
      if (state.finished === state.total) {
        updateStatus("Todas as requisições assíncronas foram processadas.");
      }
    };

    xhr.onerror = function () {
      state.finished += 1;
      onError("Erro de rede em " + url);
      if (state.finished === state.total) {
        updateStatus("Processamento concluído com erros.", true);
      }
    };

    xhr.send();
  }

  /** @param {string} message */
  function handleError(message) {
    updateStatus(message, true);
  }

  /** @param {FeaturedResponse} payload */
  function renderFeaturedProducts(payload) {
    /** @type {HTMLElement | null} */
    const list = document.getElementById("products");
    if (!list) return;

    list.innerHTML = "";

    /** @param {Product} product */
    payload.data.forEach(function (product) {
      const item = document.createElement("li");
      item.textContent =
        product.name +
        " - " +
        Number(product.price).toLocaleString("pt-BR", {
          style: "currency",
          currency: product.currency,
        });
      list.appendChild(item);
    });
  }

  /** @param {InventoryResponse} payload */
  function renderInventory(payload) {
    /** @type {HTMLElement | null} */
    const inventory = document.getElementById("inventory");
    if (!inventory) return;

    inventory.textContent = JSON.stringify(payload.data, null, 2);
  }

  /** @param {PricingResponse} payload */
  function renderPricing(payload) {
    /** @type {HTMLElement | null} */
    const pricing = document.getElementById("pricing");
    if (!pricing) return;

    pricing.textContent = JSON.stringify(payload.data, null, 2);
  }

  updateStatus("Carregando dados de múltiplas APIs REST...");

  requestJson(endpoints.featured, renderFeaturedProducts, handleError);
  requestJson(endpoints.inventory, renderInventory, handleError);
  requestJson(endpoints.pricing, renderPricing, handleError);
})();
