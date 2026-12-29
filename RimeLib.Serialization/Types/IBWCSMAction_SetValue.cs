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
	/// BWCSMAction_SetValue, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_SetValue :
		IBWCSMAction
	{
		/// <remarks>
		/// OnActionEndSetter: 'DataSetterBase' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IDataSetterBase? OnActionEndSetter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnActionStartSetter: 'DataSetterBase' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IDataSetterBase? OnActionStartSetter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnUpdateSetter: 'DataSetterBase' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IDataSetterBase? OnUpdateSetter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateInterval: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float UpdateInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
