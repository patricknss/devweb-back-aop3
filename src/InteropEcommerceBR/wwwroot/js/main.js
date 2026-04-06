(function () {
  const endpoints = {
    featured: "/api/v1/products/featured",
    inventory: "/api/v1/inventory/summary",
    pricing: "/api/v1/pricing/summary"
  };

  const state = {
    finished: 0,
    total: Object.keys(endpoints).length
  };

  function updateStatus(message, isError) {
    const statusNode = document.getElementById("status");
    statusNode.textContent = message;
    statusNode.classList.toggle("error", Boolean(isError));
  }

  function requestJson(url, onSuccess, onError) {
    const xhr = new XMLHttpRequest();
    xhr.open("GET", url, true);
    xhr.setRequestHeader("Accept", "application/json");

    xhr.onreadystatechange = function () {
      if (xhr.readyState !== XMLHttpRequest.DONE) return;

      if (xhr.status >= 200 && xhr.status < 300) {
        try {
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

  updateStatus("Carregando dados de múltiplas APIs REST...");

  requestJson(
    endpoints.featured,
    function (payload) {
      const list = document.getElementById("products");
      list.innerHTML = "";

      payload.data.forEach(function (product) {
        const item = document.createElement("li");
        item.textContent =
          product.name +
          " - " +
          Number(product.price).toLocaleString("pt-BR", {
            style: "currency",
            currency: product.currency
          });
        list.appendChild(item);
      });
    },
    function (message) {
      updateStatus(message, true);
    }
  );

  requestJson(
    endpoints.inventory,
    function (payload) {
      const inventory = document.getElementById("inventory");
      inventory.textContent = JSON.stringify(payload.data, null, 2);
    },
    function (message) {
      updateStatus(message, true);
    }
  );

  requestJson(
    endpoints.pricing,
    function (payload) {
      const pricing = document.getElementById("pricing");
      pricing.textContent = JSON.stringify(payload.data, null, 2);
    },
    function (message) {
      updateStatus(message, true);
    }
  );
})();
