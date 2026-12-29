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
	/// MessagesV3, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IMessagesV3
	{
		/// <remarks>
		/// messageId: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		int messageId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// type: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string type
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// render: 'MessageV3Render' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { asset: "", contentId: "", text: "", adUnitId: "", Data: null } in Contact.<br/>
		/// </remarks>
		IMessageV3Render render
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// action: 'MessageV3Action' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { type: "", Data: null } in Contact.<br/>
		/// </remarks>
		IMessageV3Action action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// track: 'MessageV3Track' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { experimentGrp: "", trackingTag: "", view: "", action: "", conv: "", error: "", Data: null } in Contact.<br/>
		/// </remarks>
		IMessageV3Track track
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
