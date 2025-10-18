
to use this code you need to :
1. login to your azure account and create a service bus resource give it a name space by filling out the forms click on create.wait for a minute it will deploy ,when it is done
2. locate queue on the page and create a quque give your queue a name take note of the queuename because you will use it in the code
3.  locate your namespce again by clicking on home at the top of the page.
4.  click on your namespace then locate settings and locate  Shared access policies under it.
5.  locate RootManageSharedAccessKey on the page.
6.  click on the RootManageSharedAccessKeylink and copy the primary key or secondary key that looks like the example i used. on the tab that opens
7.  and replace your namespce connectionstring with mine in the code do same for the queue name run the app
8.  go back to Aure and  you will see your message in the queue.
