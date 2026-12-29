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
	/// InfusionStatInfo, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Morrison.<br/>
	/// </remarks>
	public interface IInfusionStatInfo
	{
		/// <remarks>
		/// StatValueValue: 'GameConfigInfusionValue' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { MaxValue: 0.0, Value: 0.0, StepValue: 0.0, MinValue: 0.0, ValueType: 0 } in Morrison.<br/>
		/// </remarks>
		IGameConfigInfusionValue StatValueValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatModifier: 'StatKeyValuePair' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Key: { Category: 0, StatHash: 0, CanAssetBeNull: true }, Value: 0.0 } in Morrison.<br/>
		/// </remarks>
		IStatKeyValuePair StatModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatContext: 'StatContext' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		StatContext StatContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
