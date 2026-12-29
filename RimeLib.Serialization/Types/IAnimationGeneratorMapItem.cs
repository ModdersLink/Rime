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
	/// AnimationGeneratorMapItem, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IAnimationGeneratorMapItem :
		IDataContainer
	{
		/// <remarks>
		/// ConfigName: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string ConfigName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideConfig: 'AnimationGeneratorConfiguration' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IAnimationGeneratorConfiguration? OverrideConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrequencyList: 'AnimationFrequencyList' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IAnimationFrequencyList? FrequencyList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
