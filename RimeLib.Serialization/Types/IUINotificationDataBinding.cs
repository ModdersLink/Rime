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
	/// UINotificationDataBinding, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IUINotificationDataBinding :
		IUIDataBinding
	{
		/// <remarks>
		/// DisplayTime: 'NumberQuery' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Number: 0, Query: { DataCategory: null, DataKey: 0 } } in NFS12.<br/>
		/// </remarks>
		INumberQuery DisplayTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Header: 'TextQuery' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Text: "", Query: { DataCategory: null, DataKey: 0 } } in NFS12.<br/>
		/// </remarks>
		ITextQuery Header
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Body: 'TextQuery' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Text: "", Query: { DataCategory: null, DataKey: 0 } } in NFS12.<br/>
		/// </remarks>
		ITextQuery Body
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Button: 'ContextButton' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Button: 0, Query: { DataCategory: null, DataKey: 0 } } in NFS12.<br/>
		/// </remarks>
		IContextButton Button
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImageIcon: 'TextureAsset' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		ITextureAsset? ImageIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberValue: 'NumberQuery' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Number: 0, Query: { DataCategory: null, DataKey: 0 } } in NFS12.<br/>
		/// </remarks>
		INumberQuery NumberValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
