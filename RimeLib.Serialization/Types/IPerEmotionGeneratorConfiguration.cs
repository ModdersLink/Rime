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
	/// PerEmotionGeneratorConfiguration, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IPerEmotionGeneratorConfiguration :
		IDataContainer
	{
		/// <remarks>
		/// Name: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parent: 'PerEmotionGeneratorConfiguration' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IPerEmotionGeneratorConfiguration? Parent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoseFrequencies: 'PoseFrequency[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IPoseFrequency?> PoseFrequencies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerPoseAnimationFrequencies: 'PerPoseAnimationFrequency[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IPerPoseAnimationFrequency?> PerPoseAnimationFrequencies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
