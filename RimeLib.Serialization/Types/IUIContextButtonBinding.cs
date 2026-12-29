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
	/// UIContextButtonBinding, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IUIContextButtonBinding :
		IHUDDataBinding
	{
		/// <remarks>
		/// Button: 'HUDContextButton' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Button: 0, Query: { DataCategory: null, DataKey: 0 } } in NFS12.<br/>
		/// </remarks>
		IHUDContextButton Button
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action: 'HUDContextAction' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Action: 1, Query: { DataCategory: null, DataKey: 0 } } in NFS12.<br/>
		/// </remarks>
		IHUDContextAction Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Text: 'TextQuery' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Text: "", Query: { DataCategory: null, DataKey: 0 } } in NFS12.<br/>
		/// </remarks>
		ITextQuery Text
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionX: 'NumberQuery' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Number: 0, Query: { DataCategory: null, DataKey: 0 } } in NFS12.<br/>
		/// </remarks>
		INumberQuery PositionX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionY: 'NumberQuery' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Number: 0, Query: { DataCategory: null, DataKey: 0 } } in NFS12.<br/>
		/// </remarks>
		INumberQuery PositionY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
