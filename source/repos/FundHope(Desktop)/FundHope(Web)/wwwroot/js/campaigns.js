let currentPage = 1;  // Start with the first page
let loading = false;  // Prevent multiple requests

window.onscroll = function () {
    if (document.documentElement.scrollTop + window.innerHeight >= document.documentElement.scrollHeight - 100) {
        if (!loading) {
            loadMoreCampaigns();
        }
    }
};

function loadMoreCampaigns() {
    loading = true;
    document.getElementById('loader').style.display = 'block';  // Show loading spinner

    fetch(`/CampaignsList?handler=Campaigns&PageNumber=${currentPage + 1}`)
        .then(response => response.json())
        .then(data => {
            if (data && data.campaigns.length > 0) {
                const campaignList = document.getElementById('campaignList');
                data.campaigns.forEach(campaign => {
                    const card = document.createElement('div');
                    card.classList.add('campaign-card');
                    card.innerHTML = `
                        <div class="campaign-image">
                            <img src="${campaign.Picture}" alt="Image of ${campaign.Title}" class="campaign-image" />
                        </div>
                        <div class="campaign-info">
                            <h3>${campaign.Title}</h3>
                            <p>${campaign.Category}</p>
                            <p>${campaign.Description}</p>
                        </div>
                    `;
                    campaignList.appendChild(card);
                });

                currentPage++;
            } else {
                // If no campaigns returned, hide loader and show max message
                document.getElementById('loader').style.display = 'none';
                showMaxCampaignsMessage();
            }
            loading = false;
        })
        .catch(error => {
            console.error('Error loading more campaigns:', error);
            document.getElementById('loader').style.display = 'none';
            loading = false;
        });
}

function showMaxCampaignsMessage() {
    // Check if the message already exists
    if (!document.getElementById('maxCampaignsMessage')) {
        const message = document.createElement('div');
        message.id = 'maxCampaignsMessage';
        message.classList.add('max-campaigns-message');
        message.innerHTML = "Maximum number of campaigns reached";
        document.getElementById('campaignList').appendChild(message);
    }
}
