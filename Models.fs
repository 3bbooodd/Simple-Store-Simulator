module Models

type Product =
    { Name: string
      Price: decimal
      Description: string }

type Cart = string list
