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
	/// StarshipCustomConfig, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IStarshipCustomConfig :
		IStarshipBaseConfig
	{
		/// <remarks>
		/// AttributeModifier: 'IncomAttributeModifier[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IIncomAttributeModifier?> AttributeModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyAffectorInputs: 'ApplyAffectorInput[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IApplyAffectorInput?> ApplyAffectorInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StarshipCustomConfigUIAsset: 'StarshipCustomConfigUIAsset' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipCustomConfigUIAsset? StarshipCustomConfigUIAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
