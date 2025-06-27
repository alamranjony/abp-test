using System;
using System.Collections.Generic;
using System.Linq;
using Volo.Abp.DependencyInjection;

namespace MAS.FloraFire.ClientPortal.Messages;

public class MessageTokenProvider : IMessageTokenProvider, ITransientDependency
{
    private Dictionary<string, IEnumerable<string>> _allowedTokens;

    private Dictionary<string, IEnumerable<string>> AllowedTokens
    {
        get
        {
            if (_allowedTokens != null)
                return _allowedTokens;

            _allowedTokens = new Dictionary<string, IEnumerable<string>>
            {
                //store tokens
                {
                    TokenGroupNames.StoreTokens,
                    new[]
                    {
                        "%Store.Name%",
                        "%Store.URL%",
                        "%Store.Email%",
                        "%Store.CompanyName%",
                        "%Store.CompanyAddress%",
                        "%Store.CompanyPhoneNumber%",
                        "%Store.CompanyVat%",
                        "%Facebook.URL%",
                        "%Twitter.URL%",
                        "%YouTube.URL%",
                        "%Instagram.URL%",
                    }
                },
                //customer tokens
                {
                    TokenGroupNames.CustomerTokens,
                    new[]
                    {
                        "%Customer.Email%",
                        "%Customer.Username%",
                        "%Customer.FullName%",
                        "%Customer.FirstName%",
                        "%Customer.LastName%",
                        "%Customer.VatNumber%",
                        "%Customer.VatNumberStatus%",
                        "%Customer.CustomAttributes%",
                        "%Customer.PasswordRecoveryURL%",
                        "%Customer.AccountActivationURL%",
                        "%Customer.EmailRevalidationURL%",
                        "%Wishlist.URLForCustomer%",
                    }
                },
                //order tokens
                {
                    TokenGroupNames.OrderTokens,
                    new[]
                    {
                        "%Order.OrderNumber%",
                        "%Order.CustomerFullName%",
                        "%Order.CustomerEmail%",
                        "%Order.BillingFirstName%",
                        "%Order.BillingLastName%",
                        "%Order.BillingPhoneNumber%",
                        "%Order.BillingEmail%",
                        "%Order.BillingFaxNumber%",
                        "%Order.BillingCompany%",
                        "%Order.BillingAddress1%",
                        "%Order.BillingAddress2%",
                        "%Order.BillingCity%",
                        "%Order.BillingCounty%",
                        "%Order.BillingStateProvince%",
                        "%Order.BillingZipPostalCode%",
                        "%Order.BillingCountry%",
                        "%Order.BillingCustomAttributes%",
                        "%Order.BillingAddressLine%",
                        "%Order.Shippable%",
                        "%Order.ShippingMethod%",
                        "%Order.ShippingFirstName%",
                        "%Order.ShippingLastName%",
                        "%Order.ShippingPhoneNumber%",
                        "%Order.ShippingEmail%",
                        "%Order.ShippingFaxNumber%",
                        "%Order.ShippingCompany%",
                        "%Order.ShippingAddress1%",
                        "%Order.ShippingAddress2%",
                        "%Order.ShippingCity%",
                        "%Order.ShippingCounty%",
                        "%Order.ShippingStateProvince%",
                        "%Order.ShippingZipPostalCode%",
                        "%Order.ShippingCountry%",
                        "%Order.ShippingCustomAttributes%",
                        "%Order.ShippingAddressLine%",
                        "%Order.PaymentMethod%",
                        "%Order.VatNumber%",
                        "%Order.CustomValues%",
                        "%Order.Product(s)%",
                        "%Order.CreatedOn%",
                        "%Order.OrderURLForCustomer%",
                        "%Order.PickupInStore%",
                        "%Order.OrderId%",
                        "%Order.IsCompletelyShipped%",
                        "%Order.IsCompletelyReadyForPickup%",
                        "%Order.IsCompletelyDelivered%",
                    }
                },
                //shipment tokens
                {
                    TokenGroupNames.ShipmentTokens,
                    new[]
                    {
                        "%Shipment.ShipmentNumber%",
                        "%Shipment.TrackingNumber%",
                        "%Shipment.TrackingNumberURL%",
                        "%Shipment.Product(s)%",
                        "%Shipment.URLForCustomer%",
                    }
                },
                //refunded order tokens
                { TokenGroupNames.RefundedOrderTokens, new[] { "%Order.AmountRefunded%" } },
                //order note tokens
                {
                    TokenGroupNames.OrderNoteTokens,
                    new[] { "%Order.NewNoteText%", "%Order.OrderNoteAttachmentUrl%" }
                },
                //recurring payment tokens
                {
                    TokenGroupNames.RecurringPaymentTokens,
                    new[]
                    {
                        "%RecurringPayment.ID%",
                        "%RecurringPayment.CancelAfterFailedPayment%",
                        "%RecurringPayment.RecurringPaymentType%",
                    }
                },
                //newsletter subscription tokens
                {
                    TokenGroupNames.SubscriptionTokens,
                    new[]
                    {
                        "%NewsLetterSubscription.Email%",
                        "%NewsLetterSubscription.ActivationUrl%",
                        "%NewsLetterSubscription.DeactivationUrl%",
                    }
                },
                //product tokens
                {
                    TokenGroupNames.ProductTokens,
                    new[]
                    {
                        "%Product.ID%",
                        "%Product.Name%",
                        "%Product.ShortDescription%",
                        "%Product.ProductURLForCustomer%",
                        "%Product.SKU%",
                        "%Product.StockQuantity%",
                    }
                },
                //return request tokens
                {
                    TokenGroupNames.ReturnRequestTokens,
                    new[]
                    {
                        "%ReturnRequest.CustomNumber%",
                        "%ReturnRequest.OrderId%",
                        "%ReturnRequest.Product.Quantity%",
                        "%ReturnRequest.Product.Name%",
                        "%ReturnRequest.Reason%",
                        "%ReturnRequest.RequestedAction%",
                        "%ReturnRequest.CustomerComment%",
                        "%ReturnRequest.StaffNotes%",
                        "%ReturnRequest.Status%",
                    }
                },
                //forum tokens
                {
                    TokenGroupNames.ForumTokens,
                    new[] { "%Forums.ForumURL%", "%Forums.ForumName%" }
                },
                //forum topic tokens
                {
                    TokenGroupNames.ForumTopicTokens,
                    new[] { "%Forums.TopicURL%", "%Forums.TopicName%" }
                },
                //forum post tokens
                {
                    TokenGroupNames.ForumPostTokens,
                    new[] { "%Forums.PostAuthor%", "%Forums.PostBody%" }
                },
                //private message tokens
                {
                    TokenGroupNames.PrivateMessageTokens,
                    new[] { "%PrivateMessage.Subject%", "%PrivateMessage.Text%" }
                },
                //vendor tokens
                {
                    TokenGroupNames.VendorTokens,
                    new[] { "%Vendor.Name%", "%Vendor.Email%", "%Vendor.VendorAttributes%" }
                },
                //gift card tokens
                {
                    TokenGroupNames.GiftCardTokens,
                    new[]
                    {
                        "%GiftCard.SenderName%",
                        "%GiftCard.SenderEmail%",
                        "%GiftCard.RecipientName%",
                        "%GiftCard.RecipientEmail%",
                        "%GiftCard.Amount%",
                        "%GiftCard.CouponCode%",
                        "%GiftCard.Message%",
                    }
                },
                //product review tokens
                {
                    TokenGroupNames.ProductReviewTokens,
                    new[]
                    {
                        "%ProductReview.ProductName%",
                        "%ProductReview.Title%",
                        "%ProductReview.IsApproved%",
                        "%ProductReview.ReviewText%",
                        "%ProductReview.ReplyText%",
                    }
                },
                //attribute combination tokens
                {
                    TokenGroupNames.AttributeCombinationTokens,
                    new[]
                    {
                        "%AttributeCombination.Formatted%",
                        "%AttributeCombination.SKU%",
                        "%AttributeCombination.StockQuantity%",
                    }
                },
                //blog comment tokens
                { TokenGroupNames.BlogCommentTokens, new[] { "%BlogComment.BlogPostTitle%" } },
                //news comment tokens
                { TokenGroupNames.NewsCommentTokens, new[] { "%NewsComment.NewsTitle%" } },
                //product back in stock tokens
                {
                    TokenGroupNames.ProductBackInStockTokens,
                    new[]
                    {
                        "%BackInStockSubscription.ProductName%",
                        "%BackInStockSubscription.ProductUrl%",
                    }
                },
                //email a friend tokens
                {
                    TokenGroupNames.EmailAFriendTokens,
                    new[] { "%EmailAFriend.PersonalMessage%", "%EmailAFriend.Email%" }
                },
                //wishlist to friend tokens
                {
                    TokenGroupNames.WishlistToFriendTokens,
                    new[] { "%Wishlist.PersonalMessage%", "%Wishlist.Email%" }
                },
                //VAT validation tokens
                {
                    TokenGroupNames.VatValidation,
                    new[] { "%VatValidationResult.Name%", "%VatValidationResult.Address%" }
                },
                //contact us tokens
                {
                    TokenGroupNames.ContactUs,
                    new[]
                    {
                        "%ContactUs.SenderEmail%",
                        "%ContactUs.SenderName%",
                        "%ContactUs.Body%",
                    }
                },
                //contact vendor tokens
                {
                    TokenGroupNames.ContactVendor,
                    new[]
                    {
                        "%ContactUs.SenderEmail%",
                        "%ContactUs.SenderName%",
                        "%ContactUs.Body%",
                    }
                },
            };

            return _allowedTokens;
        }
    }

    public IEnumerable<string> GetListOfAllowedTokensAsync(IEnumerable<string>? tokenGroups = null)
    {
        var allowedTokens = AllowedTokens
            .Where(x => tokenGroups == null || tokenGroups.Contains(x.Key))
            .SelectMany(x => x.Value)
            .ToList();

        allowedTokens.AddRange(tokenGroups!);

        return allowedTokens.Distinct();
    }

    public virtual IEnumerable<string> GetTokenGroups(MessageTemplateDto messageTemplateDto)
    {
        return messageTemplateDto.Name switch
        {
            MessageTemplateSystemNames.CUSTOMER_REGISTERED_STORE_OWNER_NOTIFICATION
            or MessageTemplateSystemNames.CUSTOMER_WELCOME_MESSAGE
            or MessageTemplateSystemNames.CUSTOMER_EMAIL_VALIDATION_MESSAGE
            or MessageTemplateSystemNames.CUSTOMER_EMAIL_REVALIDATION_MESSAGE
            or MessageTemplateSystemNames.CUSTOMER_PASSWORD_RECOVERY_MESSAGE
            or MessageTemplateSystemNames.DELETE_CUSTOMER_REQUEST_STORE_OWNER_NOTIFICATION => new[]
            {
                TokenGroupNames.StoreTokens,
                TokenGroupNames.CustomerTokens,
            },

            MessageTemplateSystemNames.ORDER_PLACED_VENDOR_NOTIFICATION
            or MessageTemplateSystemNames.ORDER_PLACED_STORE_OWNER_NOTIFICATION
            or MessageTemplateSystemNames.ORDER_PLACED_AFFILIATE_NOTIFICATION
            or MessageTemplateSystemNames.ORDER_PAID_STORE_OWNER_NOTIFICATION
            or MessageTemplateSystemNames.ORDER_PAID_CUSTOMER_NOTIFICATION
            or MessageTemplateSystemNames.ORDER_PAID_VENDOR_NOTIFICATION
            or MessageTemplateSystemNames.ORDER_PAID_AFFILIATE_NOTIFICATION
            or MessageTemplateSystemNames.ORDER_PLACED_CUSTOMER_NOTIFICATION
            or MessageTemplateSystemNames.ORDER_PROCESSING_CUSTOMER_NOTIFICATION
            or MessageTemplateSystemNames.ORDER_COMPLETED_CUSTOMER_NOTIFICATION
            or MessageTemplateSystemNames.ORDER_CANCELLED_CUSTOMER_NOTIFICATION =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.OrderTokens,
                TokenGroupNames.CustomerTokens,
            ],

            MessageTemplateSystemNames.SHIPMENT_SENT_CUSTOMER_NOTIFICATION
            or MessageTemplateSystemNames.SHIPMENT_READY_FOR_PICKUP_CUSTOMER_NOTIFICATION
            or MessageTemplateSystemNames.SHIPMENT_DELIVERED_CUSTOMER_NOTIFICATION =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.ShipmentTokens,
                TokenGroupNames.OrderTokens,
                TokenGroupNames.CustomerTokens,
            ],

            MessageTemplateSystemNames.ORDER_REFUNDED_STORE_OWNER_NOTIFICATION
            or MessageTemplateSystemNames.ORDER_REFUNDED_CUSTOMER_NOTIFICATION =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.OrderTokens,
                TokenGroupNames.RefundedOrderTokens,
                TokenGroupNames.CustomerTokens,
            ],

            MessageTemplateSystemNames.NEW_ORDER_NOTE_ADDED_CUSTOMER_NOTIFICATION =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.OrderNoteTokens,
                TokenGroupNames.OrderTokens,
                TokenGroupNames.CustomerTokens,
            ],

            MessageTemplateSystemNames.RECURRING_PAYMENT_CANCELLED_STORE_OWNER_NOTIFICATION
            or MessageTemplateSystemNames.RECURRING_PAYMENT_CANCELLED_CUSTOMER_NOTIFICATION
            or MessageTemplateSystemNames.RECURRING_PAYMENT_FAILED_CUSTOMER_NOTIFICATION =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.OrderTokens,
                TokenGroupNames.CustomerTokens,
                TokenGroupNames.RecurringPaymentTokens,
            ],

            MessageTemplateSystemNames.NEWSLETTER_SUBSCRIPTION_ACTIVATION_MESSAGE
            or MessageTemplateSystemNames.NEWSLETTER_SUBSCRIPTION_DEACTIVATION_MESSAGE =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.SubscriptionTokens,
            ],

            MessageTemplateSystemNames.EMAIL_A_FRIEND_MESSAGE =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.CustomerTokens,
                TokenGroupNames.ProductTokens,
                TokenGroupNames.EmailAFriendTokens,
            ],
            MessageTemplateSystemNames.WISHLIST_TO_FRIEND_MESSAGE =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.CustomerTokens,
                TokenGroupNames.WishlistToFriendTokens,
            ],

            MessageTemplateSystemNames.NEW_RETURN_REQUEST_STORE_OWNER_NOTIFICATION
            or MessageTemplateSystemNames.NEW_RETURN_REQUEST_CUSTOMER_NOTIFICATION
            or MessageTemplateSystemNames.RETURN_REQUEST_STATUS_CHANGED_CUSTOMER_NOTIFICATION =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.OrderTokens,
                TokenGroupNames.CustomerTokens,
                TokenGroupNames.ReturnRequestTokens,
            ],

            MessageTemplateSystemNames.NEW_FORUM_TOPIC_MESSAGE =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.ForumTopicTokens,
                TokenGroupNames.ForumTokens,
                TokenGroupNames.CustomerTokens,
            ],
            MessageTemplateSystemNames.NEW_FORUM_POST_MESSAGE =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.ForumPostTokens,
                TokenGroupNames.ForumTopicTokens,
                TokenGroupNames.ForumTokens,
                TokenGroupNames.CustomerTokens,
            ],
            MessageTemplateSystemNames.PRIVATE_MESSAGE_NOTIFICATION =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.PrivateMessageTokens,
                TokenGroupNames.CustomerTokens,
            ],
            MessageTemplateSystemNames.NEW_VENDOR_ACCOUNT_APPLY_STORE_OWNER_NOTIFICATION =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.CustomerTokens,
                TokenGroupNames.VendorTokens,
            ],
            MessageTemplateSystemNames.VENDOR_INFORMATION_CHANGE_STORE_OWNER_NOTIFICATION =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.VendorTokens,
            ],
            MessageTemplateSystemNames.GIFT_CARD_NOTIFICATION =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.GiftCardTokens,
            ],

            MessageTemplateSystemNames.PRODUCT_REVIEW_STORE_OWNER_NOTIFICATION
            or MessageTemplateSystemNames.PRODUCT_REVIEW_REPLY_CUSTOMER_NOTIFICATION =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.ProductReviewTokens,
                TokenGroupNames.CustomerTokens,
            ],

            MessageTemplateSystemNames.QUANTITY_BELOW_STORE_OWNER_NOTIFICATION =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.ProductTokens,
            ],
            MessageTemplateSystemNames.QUANTITY_BELOW_ATTRIBUTE_COMBINATION_STORE_OWNER_NOTIFICATION =>

                [
                    TokenGroupNames.StoreTokens,
                    TokenGroupNames.ProductTokens,
                    TokenGroupNames.AttributeCombinationTokens,
                ],
            MessageTemplateSystemNames.NEW_VAT_SUBMITTED_STORE_OWNER_NOTIFICATION =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.CustomerTokens,
                TokenGroupNames.VatValidation,
            ],
            MessageTemplateSystemNames.BLOG_COMMENT_STORE_OWNER_NOTIFICATION =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.BlogCommentTokens,
                TokenGroupNames.CustomerTokens,
            ],
            MessageTemplateSystemNames.NEWS_COMMENT_STORE_OWNER_NOTIFICATION =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.NewsCommentTokens,
                TokenGroupNames.CustomerTokens,
            ],
            MessageTemplateSystemNames.BACK_IN_STOCK_NOTIFICATION =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.CustomerTokens,
                TokenGroupNames.ProductBackInStockTokens,
            ],
            MessageTemplateSystemNames.CONTACT_US_MESSAGE =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.ContactUs,
            ],
            MessageTemplateSystemNames.CONTACT_VENDOR_MESSAGE =>
            [
                TokenGroupNames.StoreTokens,
                TokenGroupNames.ContactVendor,
            ],
            _ => [],
        };
    }
}
