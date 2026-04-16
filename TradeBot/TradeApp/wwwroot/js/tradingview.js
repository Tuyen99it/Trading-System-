// tradingviewInterop as a class in C#
window.TradingViewInterop={ 
    loadAdvanceChart:function (elememtId,config){
        const container =document.getElementById(elememtId);
        if(!container) return; // if container is not existing, not executing any task
        container.innerHTML=""; // reset all elements inside container
        const script =document.createElement("script");
        script.src="https://s3.tradingview.com/external-embedding/embed-widget-advanced-chart.js";
        script.type="text/javascript";
        script.async=true;
        script.innerHTML=JSON.stringify(config);
        container.appendChild(script);// append script element inside container and is the last element
    }
}