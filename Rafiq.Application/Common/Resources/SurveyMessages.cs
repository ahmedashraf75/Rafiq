using System;

namespace Rafiq.Application.Common.Resources
{
    /// <summary>
    /// Human-centric localized survey messages with empathetic tone
    /// Arabic uses warm Egyptian dialect (Amiya) instead of formal Fusha
    /// </summary>
    public static class SurveyMessages
    {
        #region Low Risk Messages (Score ≤ 8)
        
        public static string GetLowRiskMessage(string lang)
        {
            return lang?.ToLower() == "ar"
                ? "زي الفل! إنتي ماشية صح وقادرة تتعاملي مع الأمومة بشكل جميل. ده شيء رائع جداً"
                : "You're doing great! It looks like you're handling motherhood beautifully. That's wonderful!";
        }
        
        public static string GetLowRiskAdvice(string lang)
        {
            return lang?.ToLower() == "ar"
                ? @"استمري على نفس الطريقة:
• خدي كفايتك من النوم لما البيبي ينام
• اهتمي بأكلك وشربك
• اقضي وقت مع حد بتحبيه يشاركك الفرحة
• اعملي حاجة تحبيها كل يوم"
                : @"Keep up the good work:
• Rest when your baby sleeps
• Eat well and stay hydrated  
• Spend time with loved ones
• Do something you enjoy daily";
        }
        
        #endregion
        
        #region Moderate Risk Messages (Score 9-12)
        
        public static string GetModerateRiskMessage(string lang)
        {
            return lang?.ToLower() == "ar"
                ? "حاسين بيكي. الفترة دي مجهدة شوية ومحتاجة دعم، ودي حاجة طبيعية أوي عند أمهات كتير"
                : "We hear you. This period can be challenging, and many mothers feel this way. You're not alone.";
        }
        
        public static string GetModerateRiskAdvice(string lang)
        {
            return lang?.ToLower() == "ar"
                ? @"ننصحك بالخطوات دي:
• شاركي مشاعرك مع حد قريب منك
• انضمي لمجموعة دعم لو تقدري
• اهتمي بنفسك كل يوم

الدعم المهني هيساعدك كتير. إحنا هنا عشان نساندك"
                : @"We recommend:
• Share your feelings with someone you trust
• Join a support group if possible
• Practice daily self-care

Professional support can help. We're here for you.";
        }
        
        #endregion
        
        #region High Risk Messages (Score ≥ 13)
        
        public static string GetHighRiskMessage(string lang)
        {
            return lang?.ToLower() == "ar"
                ? "إحنا جنبك، وعايزينك تطمني. بس محتاجين رأي دكتور عشان يساعدك ترتاحي بسرعة"
                : "We're with you, and we want you to feel safe. Please reach out to a doctor so you can get the help you need.";
        }
        
        public static string GetHighRiskAdvice(string lang)
        {
            return lang?.ToLower() == "ar"
                ? @"⚠️ محتاجين نتصرف بسرعة عشان نطمنك:
• اتصلي بدكتورك أو أخصائي نفسي النهاردة
• كلمي حد من أهلك يكون جنبك
• متستنيش، كل ما نتحرك بدري كل ما هنرتاح أسرع
• لو حسيتي إنك في خطر، روحي المستشفى أو اتصلي بالطوارئ

اللي بتحسي بيه حقيقي ومحتاج دعم مهني. مع المساعدة الصح، هترجعي لطبيعتك تاني"
                : @"⚠️ Let's get you feeling better quickly:
• Contact your doctor or mental health provider today
• Have a trusted family member or friend stay with you  
• Don't wait - early support helps the most
• If you're in danger, go to the hospital or call emergency services

What you're feeling is real and needs professional support. With the right help, you will feel like yourself again.";
        }
        
        #endregion
        
        #region Emergency Message (Question 10 Positive)
        
        public static string GetEmergencyMessage(string lang)
        {
            return lang?.ToLower() == "ar"
                ? @"🚨 لاحظنا إن في أفكار مقلقة. إحنا عايزينك في أمان:

اعملي كده فوراً:
• اتصلي بالطوارئ أو خط المساعدة
• اتصلي بدكتورك أو أقرب مستشفى
• متسيبيش نفسك لوحدك، ابقي مع حد تثقي فيه
• لو محتاجة تتكلمي، اتصلي بخط الدعم النفسي

خطوط المساعدة متاحة ٢٤ ساعة. إحنا جنبك ومستنينك تطمني"
                : @"🚨 We noticed some concerning thoughts. We want you safe:

Please do this right now:
• Call emergency services or a crisis hotline
• Contact your doctor or nearest hospital
• Don't stay alone - be with someone you trust
• If you need to talk, call a mental health support line

Help is available 24/7. We're with you and want you to be okay.";
        }
        
        #endregion
        
        #region Frequency Validation Error
        
        public static string GetFrequencyErrorMessage(
            string lang, 
            DateTime lastCreatedAt, 
            DateTime nextAllowedDate, 
            int daysRemaining, 
            double hoursRemaining)
        {
            if (lang?.ToLower() == "ar")
            {
                return $@"عملتي الاستبيان قريب ({daysRemaining} أيام فاتوا).
عشان نتابع حالتك بدقة، ممكن تعمليه تاني يوم {nextAllowedDate:dd/MM/yyyy}
(باقي حوالي {daysRemaining} يوم)";
            }
            else
            {
                return $@"You took the survey recently ({daysRemaining} days ago).
To track your well-being accurately, you can take it again on {nextAllowedDate:MM/dd/yyyy}
(About {daysRemaining} days remaining)";
            }
        }
        
        #endregion
    }
}
