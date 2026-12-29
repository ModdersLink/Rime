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
	/// IgniteAudioBridgeEntityData, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IIgniteAudioBridgeEntityData :
		ISyncUpdateClientEntityData
	{
		/// <remarks>
		/// OutputEvents: 'CString[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<string> OutputEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputProperties: 'BridgeOutputProperty[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IBridgeOutputProperty> OutputProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputEvents: 'CString[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<string> InputEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BridgeName: 'CString' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Madden26, LayoutImmutable in FC25, Madden25, Talladega.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		string BridgeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputProperties: 'BridgeInputProperty[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IBridgeInputProperty> InputProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Links: 'BridgeLink[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IBridgeLink> Links
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BridgeType: 'BridgeClientType' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Talladega.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		BridgeClientType BridgeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
