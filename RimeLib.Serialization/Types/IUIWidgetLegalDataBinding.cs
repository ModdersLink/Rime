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
	/// UIWidgetLegalDataBinding, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IUIWidgetLegalDataBinding :
		IUIDataBinding
	{
		/// <remarks>
		/// StaticNType: 'Int32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: -1 in NFS12.<br/>
		/// </remarks>
		int StaticNType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicNType: 'UIDataSourceInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in NFS12.<br/>
		/// </remarks>
		IUIDataSourceInfo DynamicNType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LegalText: 'TextQuery' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Text: "", Query: { DataCategory: null, DataKey: 0 } } in NFS12.<br/>
		/// </remarks>
		ITextQuery LegalText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
