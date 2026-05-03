function showDetails(button) {
    let details = button.nextElementSibling;
    if (details.style.display === "block") 
        {
        details.style.display = "none";
        button.textContent = "عرض المزيد";
        } 
    else
        {
        details.style.display = "block";
        button.textContent = "إخفاء ";
        }
}