///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// UIWebViewWidgetData, declared in Casablanca, Contact, FC25, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Roboto, Tunguska, Walrus, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, FC25, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Roboto, Tunguska, Walrus, Warsaw.<br/>
	/// </remarks>
	public interface IUIWebViewWidgetData :
		IBFUIWidgetEntityData,
		IUIWidgetEntityData,
		IUILegacyWidgetEntityData
	{
		/// <remarks>
		/// URL: 'CString' in Casablanca, Contact, Genesis, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, Genesis, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, Contact, Genesis, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		string URL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Persistent: 'Boolean' in Casablanca, Genesis, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Genesis, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool Persistent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseOnInput: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool CloseOnInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
