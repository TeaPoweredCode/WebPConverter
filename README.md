# WebPConverter

I needed to convert a load of images into the webp format and didn’t want to upload them all to some website that you just have to “trust” or have file limits.

Do you like GUIs or CLIs, I have you covered.

## Windows App
Drag drop image files onto the drop area , webp files will be saved to the same folders of the source images.
![Windows app](WindowsApp.webp)

## Console App
Open up your terminal in the folder you want to convert the images and call the ConsoleApp.exe
![Console app](ConsoleApp.webp)

Optional start arguments , each skip the relevant step to make things quicker  
ConsoleApp.exe  
&emsp; a | Convert all images in folder  
&emsp; q:1-100 | Output quality, allows 1-100  
&emsp; d:y-n | Delete / Leave source images after convert, allows y or n  