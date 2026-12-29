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
	/// MEPlayerRefill, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEPlayerRefill :
		IUIBaseSelectorChildItem
	{
		/// <remarks>
		/// RefillOption: 'ERefillOptionType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		ERefillOptionType RefillOption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OptionIndex: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint OptionIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalizedCurrentAmount: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: -1.0 in Contact.<br/>
		/// </remarks>
		float NormalizedCurrentAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RefillIndividual: 'MEPlayerRefillBar' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { NormalizedAmount: 0.0, Cost: 0 } in Contact.<br/>
		/// </remarks>
		IMEPlayerRefillBar RefillIndividual
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RefillAll: 'MEPlayerRefillBar' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { NormalizedAmount: 0.0, Cost: 0 } in Contact.<br/>
		/// </remarks>
		IMEPlayerRefillBar RefillAll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
