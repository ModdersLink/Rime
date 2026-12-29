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
	/// MapDecoratablePoiProviderEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IMapDecoratablePoiProviderEntityData :
		IMapPointOfInterestProviderEntityData
	{
		/// <remarks>
		/// ClampedDecorationRules: 'DecoratorRuleAsset[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IDecoratorRuleAsset?> ClampedDecorationRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleTransform: 'LinearTransform' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Roboto.<br/>
		/// </remarks>
		ILinearTransform VehicleTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PointOfInterestBlueprint: 'RimeWidgetBlueprint' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IRimeWidgetBlueprint? PointOfInterestBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalDecorationRules: 'DecoratorRuleAsset[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IDecoratorRuleAsset?> NormalDecorationRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameplayTags: 'GameplayTag[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IGameplayTag?> GameplayTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
