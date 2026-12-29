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
	/// ContextDatabaseChooserData, declared in Casablanca, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IContextDatabaseChooserData :
		IDataContainer
	{
		/// <summary>
		/// The type of ContextDatabaseChooserData.IntValueChannels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IIntChannelData?&gt;: 'IntChannelData[]' from Casablanca, Walrus.<br/>
		/// IList&lt;IPublicIntChannelRef&gt;: 'PublicIntChannelRef[]' from Kingston.<br/>
		/// </remarks>
		public union IntValueChannelsUnion(IList<IIntChannelData?>, IList<IPublicIntChannelRef>);

		/// <summary>
		/// The type of ContextDatabaseChooserData.EnumValueChannels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IIntChannelData?&gt;: 'IntChannelData[]' from Casablanca, Walrus.<br/>
		/// IList&lt;IPublicIntChannelRef&gt;: 'PublicIntChannelRef[]' from Kingston.<br/>
		/// </remarks>
		public union EnumValueChannelsUnion(IList<IIntChannelData?>, IList<IPublicIntChannelRef>);

		/// <summary>
		/// The type of ContextDatabaseChooserData.BitmapValueChannels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IIntChannelData?&gt;: 'IntChannelData[]' from Casablanca, Walrus.<br/>
		/// IList&lt;IPublicIntChannelRef&gt;: 'PublicIntChannelRef[]' from Kingston.<br/>
		/// </remarks>
		public union BitmapValueChannelsUnion(IList<IIntChannelData?>, IList<IPublicIntChannelRef>);

		/// <summary>
		/// The type of ContextDatabaseChooserData.BoolValueChannels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IBoolChannelData?&gt;: 'BoolChannelData[]' from Casablanca, Walrus.<br/>
		/// IList&lt;IPublicBoolChannelRef&gt;: 'PublicBoolChannelRef[]' from Kingston.<br/>
		/// </remarks>
		public union BoolValueChannelsUnion(IList<IBoolChannelData?>, IList<IPublicBoolChannelRef>);

		/// <summary>
		/// The type of ContextDatabaseChooserData.FloatValueChannels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IFloatChannelData?&gt;: 'FloatChannelData[]' from Casablanca, Walrus.<br/>
		/// IList&lt;IPublicFloatChannelRef&gt;: 'PublicFloatChannelRef[]' from Kingston.<br/>
		/// </remarks>
		public union FloatValueChannelsUnion(IList<IFloatChannelData?>, IList<IPublicFloatChannelRef>);

		/// <remarks>
		/// IntValueChannels: 'IntChannelData[]' in Casablanca, Walrus, 'PublicIntChannelRef[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		IntValueChannelsUnion IntValueChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubjectIntValues: 'ContextDatabaseChooserIntData[]' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IContextDatabaseChooserIntData> SubjectIntValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnumValueChannels: 'IntChannelData[]' in Casablanca, Walrus, 'PublicIntChannelRef[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		EnumValueChannelsUnion EnumValueChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubjectEnumMasks: 'UInt64[]' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		IList<ulong> SubjectEnumMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BitmapValueChannels: 'IntChannelData[]' in Casablanca, Walrus, 'PublicIntChannelRef[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		BitmapValueChannelsUnion BitmapValueChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubjectBitmaps: 'ContextDatabaseChooserBitmapData[]' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IContextDatabaseChooserBitmapData> SubjectBitmaps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoolValueChannels: 'BoolChannelData[]' in Casablanca, Walrus, 'PublicBoolChannelRef[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		BoolValueChannelsUnion BoolValueChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubjectBoolMasks: 'UInt8[]' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		IList<byte> SubjectBoolMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubjectBoolSignificanceMasks: 'UInt8[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<byte> SubjectBoolSignificanceMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatValueChannels: 'FloatChannelData[]' in Casablanca, Walrus, 'PublicFloatChannelRef[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		FloatValueChannelsUnion FloatValueChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubjectFloatRanges: 'ContextDatabaseChooserFloatData[]' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IContextDatabaseChooserFloatData> SubjectFloatRanges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
