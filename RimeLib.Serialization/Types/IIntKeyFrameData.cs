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
	/// IntKeyFrameData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IIntKeyFrameData
	{
		/// <summary>
		/// The type of IntKeyFrameData.CopyFrom, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicIntChannelRef: 'PublicIntChannelRef' from Kingston.<br/>
		/// </remarks>
		public union CopyFromUnion(IIntChannelData?, IPublicIntChannelRef);

		/// <remarks>
		/// ResetMode: 'TagResetMode' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		TagResetMode ResetMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Time: 'UInt32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		uint Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Length: 'UInt32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		uint Length
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Int32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		int Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetValue: 'Int32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		int ResetValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CopyFrom: 'IntChannelData' in Casablanca, Incom, Walrus, 'PublicIntChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		CopyFromUnion CopyFrom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
