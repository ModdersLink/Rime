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
	/// MessageInfo, declared in DAI, MOHW, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI, MOHW, Venice.<br/>
	/// </remarks>
	public interface IMessageInfo
	{
		/// <remarks>
		/// RowTypeName: 'CString' in DAI, MOHW, Venice.<br/>
		/// Flags: LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: "Chat" in DAI, Venice, "" in MOHW.<br/>
		/// </remarks>
		string RowTypeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MessageQueueSize: 'UInt32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 1 in DAI, Venice.<br/>
		/// </remarks>
		uint MessageQueueSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalMessageTime: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 5.0 in DAI, Venice.<br/>
		/// </remarks>
		float NormalMessageTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShortMessageTime: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 1.0 in DAI, Venice.<br/>
		/// </remarks>
		float ShortMessageTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
